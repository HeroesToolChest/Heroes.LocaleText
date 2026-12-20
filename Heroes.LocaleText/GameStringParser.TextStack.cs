namespace Heroes.LocaleText;

/// <content>
/// Splitting the gamestring into the text stack, the ranges of text and tags that the descriptions are built from.
/// </content>
internal sealed partial class GameStringParser
{
    // where the walk through the gamestring is at, only used while constructing the text stack
    private int _startingIndex;
    private int _index;

    // checks if the end tag matches the start tag
    private static bool IsTagsMatch(ReadOnlySpan<char> startTag, ReadOnlySpan<char> endTag)
    {
        // strips both the < and >, so tags with no attributes (e.g. <c>) also match
        return GetEndTagCharType(startTag).Equals(endTag.Trim("</> "), StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsNewLineTag(ReadOnlySpan<char> tag) => tag.Equals("<n/>", StringComparison.OrdinalIgnoreCase) || tag.Equals("</n>", StringComparison.OrdinalIgnoreCase) || tag.Equals("<n>", StringComparison.OrdinalIgnoreCase);

    private static bool IsSpaceTag(ReadOnlySpan<char> tag) => tag.Equals("<sp/>", StringComparison.OrdinalIgnoreCase) || tag.Equals("</sp>", StringComparison.OrdinalIgnoreCase) || tag.Equals("<sp>", StringComparison.OrdinalIgnoreCase);

    private static bool IsSelfCloseTag(ReadOnlySpan<char> tag)
    {
        // <li> tags are a thing inside of an <ol> or <ul>, but since no tooltips actually use them so far we can ignore them
        return !tag.Equals("<li/>", StringComparison.OrdinalIgnoreCase) && tag.Length > 3 && tag.EndsWith("/>", StringComparison.OrdinalIgnoreCase);
    }

    // digits with at most one decimal separator, which can be a period or the locale's decimal separator
    private static bool IsDigits(ReadOnlySpan<char> value, char decimalSeparator)
    {
        // whitespace doesn't need its own check, the loop rejects it
        if (value.IsEmpty)
            return false;

        bool hasSeparator = false;

        foreach (char c in value)
        {
            if (char.IsAsciiDigit(c))
                continue;

            if (hasSeparator || (c != '.' && c != decimalSeparator))
                return false;

            hasSeparator = true;
        }

        return true;
    }

    // the inside of a level expression {{value:formula:precision}}, e.g. 1488:scaled(31,0.0400390625)*48:0
    // the value is as the tooltip shows it (a leading minus, then digits), the formula is anything without tag characters or braces,
    // and the precision is digits. The formula has no colons, so the first and last colons split the three parts
    private static bool IsLevelExpression(ReadOnlySpan<char> content, char decimalSeparator)
    {
        int valueEnd = content.IndexOf(':');
        int formulaEnd = content.LastIndexOf(':');

        if (valueEnd < 0 || formulaEnd <= valueEnd + 1)
            return false;

        ReadOnlySpan<char> value = content[..valueEnd];
        ReadOnlySpan<char> formula = content[(valueEnd + 1)..formulaEnd];
        ReadOnlySpan<char> precision = content[(formulaEnd + 1)..];

        if (value.StartsWith('-'))
            value = value[1..];

        return IsDigits(value, decimalSeparator) &&
            !formula.ContainsAny(_formulaInvalidChars) &&
            !precision.IsEmpty &&
            !precision.ContainsAnyExceptInRange('0', '9');
    }

    private void ConstructTextStack(ReadOnlySpan<char> gameString, Range? startTag = null)
    {
        _startingIndex = _index;

        while (_index < gameString.Length)
        {
            // skip to the next special character
            int nextSpecialIndex = gameString[_index..].IndexOfAny(_specialChars);
            if (nextSpecialIndex < 0)
            {
                _index = gameString.Length;

                break;
            }

            _index += nextSpecialIndex;

            if (gameString[_index] == '<' && _index + 1 < gameString.Length && gameString[_index + 1] != ' ')
            {
                bool pushedText = PushNormalText();

                if (TryParseTag(gameString, out Range tag, out bool isStartTag))
                {
                    ReadOnlySpan<char> tagText = gameString[tag];

                    if (IsNewLineTag(tagText))
                    {
                        // nested, so the outer tag is closed before the newline and opened again after it
                        if (startTag.HasValue)
                        {
                            PushOuterTagEnd(gameString, startTag.Value);

                            _textStack.Add(new TextRange(tag, TextType.Newline));
                            _textStack.Add(new TextRange(startTag.Value, TextType.StartTag));
                        }
                        else
                        {
                            _textStack.Add(new TextRange(tag, TextType.Newline));
                        }
                    }
                    else if (IsSpaceTag(tagText))
                    {
                        _textStack.Add(new TextRange(tag, TextType.SpaceTag));
                    }
                    else if (isStartTag)
                    {
                        // nested, so the outer tag is closed before the inner tag and opened again after it
                        if (startTag.HasValue)
                            PushOuterTagEnd(gameString, startTag.Value);

                        _textStack.Add(new TextRange(tag, TextType.StartTag));

                        ConstructTextStack(gameString, tag);

                        if (startTag.HasValue)
                            _textStack.Add(new TextRange(startTag.Value, TextType.StartTag));
                    }
                    else if (startTag.HasValue && IsTagsMatch(gameString[startTag.Value], tagText))
                    {
                        _textStack.Add(new TextRange(tag, TextType.EndTag));

                        return;
                    }
                    else if (IsSelfCloseTag(tagText))
                    {
                        // also inside of a start tag, since it doesn't nest
                        _textStack.Add(new TextRange(tag, TextType.SelfCloseTag));
                    }
                }
                else
                {
                    // not a tag, so take back the text and push it again with the < included
                    if (pushedText)
                        _textStack.RemoveAt(_textStack.Count - 1);

                    PushNormalText();
                }

                _startingIndex = _index;
            }
            else if (gameString[_index] == '~' && _index + 1 < gameString.Length && gameString[_index + 1] == '~')
            {
                bool pushedText = PushNormalText();

                if (TryParseScalingToken(gameString, out Range tag))
                {
                    _textStack.Add(new TextRange(tag, TextType.ScalingToken));

                    _startingIndex = _index;
                }
                else if (pushedText)
                {
                    // not a scaling token, so take back the text and let it carry on past the ~~
                    _textStack.RemoveAt(_textStack.Count - 1);
                }
            }
            else if (gameString[_index] == '{' && _index + 1 < gameString.Length && gameString[_index + 1] == '{')
            {
                bool pushedText = PushNormalText();

                if (TryParseLevelExpression(gameString, out Range tag))
                {
                    _textStack.Add(new TextRange(tag, TextType.LevelExpression));

                    _startingIndex = _index;
                }
                else if (pushedText)
                {
                    // not a level expression, so take back the text and let it carry on past the {
                    _textStack.RemoveAt(_textStack.Count - 1);
                }
            }
            else if (gameString[_index] == '#' && _index + 1 < gameString.Length && gameString[_index + 1] == '#')
            {
                bool pushedText = PushNormalText();

                if (TryParseErrorToken(gameString, out Range tag))
                {
                    _textStack.Add(new TextRange(tag, TextType.ErrorToken));

                    _startingIndex = _index;
                }
                else if (pushedText)
                {
                    // not an error token, so take back the text and let it carry on past the ##
                    _textStack.RemoveAt(_textStack.Count - 1);
                }
            }
            else if (gameString[_index] == '%' && _index == _startingIndex && _textStack.Count > 0 && _textStack[^1].Type == TextType.ScalingToken)
            {
                // only when the percent is right after the scaling token, otherwise the text in between would get moved too
                // push the percent as text, then swap it in front of the scaling token
                _index++;

                PushNormalText();

                (_textStack[^1], _textStack[^2]) = (_textStack[^2], _textStack[^1]);

                _startingIndex = _index;
            }
            else
            {
                _index++;
            }
        }

        // reached the end of the string without finding the matching end tag (that case returns early)
        PushNormalText();

        if (startTag.HasValue)
            _textStack.Add(new TextRange(startTag.Value, TextType.MissingEndTag));
    }

    // pushes the text from the starting index up to the current index, returns false if there is no text
    private bool PushNormalText()
    {
        if (_index <= _startingIndex)
            return false;

        _textStack.Add(new TextRange(_startingIndex, _index, TextType.Text));
        return true;
    }

    // closes the outer tag with its end tag, or marks it as missing one
    private void PushOuterTagEnd(ReadOnlySpan<char> gameString, Range outerStartTag)
    {
        if (TryGetEndTag(gameString, outerStartTag, out Range endTag))
            _textStack.Add(new TextRange(endTag, TextType.EndTag));
        else
            _textStack.Add(new TextRange(outerStartTag, TextType.MissingEndTag));
    }

    // the current index is at a <
    private bool TryParseTag(ReadOnlySpan<char> gameString, out Range tag, out bool isStartTag)
    {
        // the next < or > after the starting <
        int nextBracketIndex = gameString[(_index + 1)..].IndexOfAny('<', '>') + 1;

        if (nextBracketIndex > 0 && gameString[_index + nextBracketIndex] == '>')
        {
            tag = new Range(_index, _index + nextBracketIndex + 1);

            ReadOnlySpan<char> tagText = gameString[tag];
            isStartTag = tagText[1] != '/' && tagText[^2] != '/';

            _index += nextBracketIndex + 1;

            return true;
        }

        tag = default;
        isStartTag = false;

        // not a tag, so carry on from the next < if there is one
        _index += nextBracketIndex > 0 ? nextBracketIndex : 1;

        return false;
    }

    // the current index is at the first ~ of a ~~
    private bool TryParseScalingToken(ReadOnlySpan<char> gameString, out Range tag)
    {
        int valueStart = _index + 2;
        int valueLength = gameString[valueStart..].IndexOf("~~");

        if (valueLength >= 0 && IsDigits(gameString.Slice(valueStart, valueLength), _decimalSeparator))
        {
            int tagEnd = valueStart + valueLength + 2;

            tag = new Range(_index, tagEnd);
            _index = tagEnd;

            return true;
        }

        tag = default;
        _index += 2;

        return false;
    }

    // the current index is at the first { of a {{, e.g. {{1488:scaled(31,0.0400390625)*48:0}}
    private bool TryParseLevelExpression(ReadOnlySpan<char> gameString, out Range tag)
    {
        int contentStart = _index + 2;
        int contentLength = gameString[contentStart..].IndexOf("}}");

        if (contentLength >= 0 && IsLevelExpression(gameString.Slice(contentStart, contentLength), _decimalSeparator))
        {
            int tagEnd = contentStart + contentLength + 2;

            tag = new Range(_index, tagEnd);
            _index = tagEnd;

            return true;
        }

        tag = default;

        // only past the first {, so a level expression that comes after an extra { (e.g. {{{5:scaled(5,0.04):0}}) is still found
        _index++;

        return false;
    }

    // the current index is at the first # of a ##
    private bool TryParseErrorToken(ReadOnlySpan<char> gameString, out Range tag)
    {
        if (gameString[_index..].StartsWith(GameStringText.ErrorToken, StringComparison.Ordinal))
        {
            int tagEnd = _index + GameStringText.ErrorToken.Length;

            tag = new Range(_index, tagEnd);
            _index = tagEnd;

            return true;
        }

        tag = default;

        // only past the first #, so an error token that comes after an extra # (e.g. ###ERROR##) is still found
        _index++;

        return false;
    }

    // find the index of the end tag
    private bool TryGetEndTag(ReadOnlySpan<char> gameString, Range startTag, out Range endTag)
    {
        ReadOnlySpan<char> currentTextSpan = gameString[_index..];

        // find the tag type
        ReadOnlySpan<char> tagTypeSpan = GetEndTagCharType(gameString[startTag]);

        int searchLength = tagTypeSpan.Length + 3; // </ + tagType + >

        for (int i = 0; i <= currentTextSpan.Length - searchLength; i++)
        {
            int next = currentTextSpan[i..].IndexOf('<');

            if (next < 0)
                break;

            i += next;

            if (i > currentTextSpan.Length - searchLength)
                break;

            if (currentTextSpan[i + 1] == '/' &&
                currentTextSpan[i + searchLength - 1] == '>' &&
                currentTextSpan.Slice(i + 2, tagTypeSpan.Length).Equals(tagTypeSpan, StringComparison.OrdinalIgnoreCase))
            {
                endTag = new Range(_index + i, _index + i + searchLength);
                return true;
            }
        }

        endTag = default;
        return false;
    }
}
