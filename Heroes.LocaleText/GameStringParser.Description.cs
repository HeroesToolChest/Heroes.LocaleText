using System.Buffers;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Heroes.LocaleText;

/// <content>
/// Building the description text from the text stack.
/// </content>
internal sealed partial class GameStringParser
{
    // the attributes on a scaling tag's start tag, for working out the value at a level (the formula has operators and parentheses, but is in quotes)
    private const string _scalingPrecisionAttributeName = "precision";
    private const string _scalingFormulaAttributeName = "formula";

    private static readonly NumberFormatInfo _commaDecimalNumberFormat = NumberFormatInfo.ReadOnly(new NumberFormatInfo() { NumberDecimalSeparator = "," });

    // removes the formula and precision attributes (and the whitespace before each) from a start tag, in place, and returns the new length.
    // these are the attributes a scaling tag's start tag has for working out the value at a level,
    // e.g. <c val="#ColorGray" formula="scaled(55.3,0.0400390625)" precision="0"> becomes <c val="#ColorGray">
    private static int RemoveScalingAttributes(Span<char> tag)
    {
        int writeIndex = 0;
        int readIndex = 0;

        while (readIndex < tag.Length)
        {
            char current = tag[readIndex];

            if (current == '"')
            {
                // a quoted value is copied as is, so its spaces and text aren't mistaken for attributes
                int endQuoteOffset = tag[(readIndex + 1)..].IndexOf('"');
                int copyEnd = endQuoteOffset < 0 ? tag.Length : readIndex + endQuoteOffset + 2;

                while (readIndex < copyEnd)
                    tag[writeIndex++] = tag[readIndex++];

                continue;
            }

            if (char.IsWhiteSpace(current) && TryGetScalingAttributeEnd(tag, readIndex, out int attributeEnd))
            {
                readIndex = attributeEnd;

                continue;
            }

            tag[writeIndex++] = tag[readIndex++];
        }

        return writeIndex;
    }

    // whitespaceIndex is at the whitespace before an attribute, the end is just past the attribute's closing quote
    private static bool TryGetScalingAttributeEnd(ReadOnlySpan<char> tag, int whitespaceIndex, out int attributeEnd)
    {
        attributeEnd = 0;

        int nameStart = whitespaceIndex;
        while (nameStart < tag.Length && char.IsWhiteSpace(tag[nameStart]))
            nameStart++;

        int equalsOffset = tag[nameStart..].IndexOf('=');
        if (equalsOffset < 1)
            return false;

        ReadOnlySpan<char> name = tag.Slice(nameStart, equalsOffset).TrimEnd();

        if (!name.Equals(_scalingPrecisionAttributeName, StringComparison.OrdinalIgnoreCase) &&
            !name.Equals(_scalingFormulaAttributeName, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        int startQuote = nameStart + equalsOffset + 1;
        while (startQuote < tag.Length && char.IsWhiteSpace(tag[startQuote]))
            startQuote++;

        if (startQuote >= tag.Length || tag[startQuote] != '"')
            return false;

        int endQuoteOffset = tag[(startQuote + 1)..].IndexOf('"');
        if (endQuoteOffset < 0)
            return false;

        attributeEnd = startQuote + endQuoteOffset + 2;

        return true;
    }

    // the value already passed IsDigits, so a comma can only be the decimal separator
    private static bool TryParseScalingValue(ReadOnlySpan<char> value, out double result)
    {
        NumberFormatInfo numberFormat = value.Contains(',') ? _commaDecimalNumberFormat : NumberFormatInfo.InvariantInfo;

        return double.TryParse(value, NumberStyles.AllowDecimalPoint, numberFormat, out result);
    }

    private static void CopyEndTag(Span<char> buffer, ref int offset, ReadOnlySpan<char> tagType)
    {
        buffer[offset++] = '<';
        buffer[offset++] = '/';

        // lowercase to match the start tag, which gets lowercased by CleanUpTag
        offset += tagType.ToLowerInvariant(buffer[offset..]);
        buffer[offset++] = '>';
    }

    private string BuildDescription(GameStringFlags flags)
    {
        EnsureParsed();

        if (_isPlainText)
            return _description;

        if (_textStack.Count < 1)
            return string.Empty;

        ReadOnlySpan<char> gameString = _description;
        int totalSize = GetSizeOfBuffer(gameString, flags);

        char[]? rentedBuffer = null;
        Span<char> buffer = totalSize < 1024 ? stackalloc char[totalSize] : (rentedBuffer = ArrayPool<char>.Shared.Rent(totalSize));

        // a start tag is only copied in once there is text for it, so empty tags are dropped
        ReadOnlySpan<char> startTag = [];
        int currentOffset = 0;

        foreach (TextRange item in CollectionsMarshal.AsSpan(_textStack))
        {
            ReadOnlySpan<char> itemText = item.GetText(gameString);

            switch (item.Type)
            {
                case TextType.Newline:
                    if (flags.NewLineTag == TagFlag.Include)
                        CopyIntoBuffer(buffer, ref currentOffset, "<n/>", false);
                    else if (flags.NewLineTag == TagFlag.Eval)
                        CopyIntoBuffer(buffer, ref currentOffset, " ", false);
                    break;
                case TextType.SpaceTag:
                    if (flags.SpaceTag == TagFlag.Include)
                        CopyIntoBuffer(buffer, ref currentOffset, itemText, false);
                    else if (flags.SpaceTag == TagFlag.Eval)
                        CopyIntoBuffer(buffer, ref currentOffset, " ", false);
                    break;
                case TextType.StartTag:
                    startTag = itemText;
                    break;
                case TextType.MissingEndTag:
                case TextType.EndTag:
                    if (flags.ColorTags == TagFlag.Include)
                    {
                        if (startTag.IsEmpty)
                        {
                            if (item.Type == TextType.EndTag)
                                CopyIntoBuffer(buffer, ref currentOffset, itemText, true);
                            else
                                CopyEndTag(buffer, ref currentOffset, GetEndTagCharType(itemText));
                        }
                        else
                        {
                            // dont save, empty tag
                            startTag = [];
                        }
                    }

                    break;
                case TextType.ScalingTag:
                    if (flags.ScalingTag != TagFlag.None && flags.ColorTags == TagFlag.Include && !startTag.IsEmpty)
                    {
                        int startTagOffset = currentOffset;

                        CopyStartTag(buffer, startTag, ref currentOffset);
                        startTag = [];

                        // the attributes for working out the value at a level go with the scaling value (~~x~~), so they're removed when it's turned into text
                        if (flags.ScalingTag == TagFlag.Eval)
                            currentOffset = startTagOffset + RemoveScalingAttributes(buffer[startTagOffset..currentOffset]);
                    }

                    if (flags.ScalingTag == TagFlag.Eval && TryParseScalingValue(itemText.Trim('~'), out double scaleValue))
                        CopyScalingText(buffer, ref currentOffset, scaleValue);
                    else if (flags.ScalingTag == TagFlag.Include)
                        CopyIntoBuffer(buffer, ref currentOffset, itemText, false);

                    break;
                case TextType.SelfCloseTag:
                    if (flags.ColorTags == TagFlag.Include)
                    {
                        // it counts as text, so it stays inside the tag it's in and that tag isn't dropped as empty
                        if (!startTag.IsEmpty)
                        {
                            CopyStartTag(buffer, startTag, ref currentOffset);
                            startTag = [];
                        }

                        CopyIntoBuffer(buffer, ref currentOffset, itemText, false);
                    }

                    break;
                default:
                    // an excluded error tag doesn't count as text, so a start tag before it stays pending (and is dropped if the tag ends up empty)
                    if (item.Type == TextType.ErrorTag && flags.ErrorTag != TagFlag.Include)
                        break;

                    if (flags.ColorTags == TagFlag.Include && !startTag.IsEmpty)
                    {
                        CopyStartTag(buffer, startTag, ref currentOffset);
                        startTag = [];
                    }

                    CopyIntoBuffer(buffer, ref currentOffset, itemText, false);

                    break;
            }
        }

        // slice, so no null chars the end
        ReadOnlySpan<char> result = buffer[..currentOffset];

        // reuse the original string if nothing changed, saves an allocation
        string description = result.SequenceEqual(gameString) ? _description : result.ToString();

        if (rentedBuffer is not null)
            ArrayPool<char>.Shared.Return(rentedBuffer);

        return description;
    }

    private int GetSizeOfBuffer(ReadOnlySpan<char> gameString, GameStringFlags flags)
    {
        int sum = 0;

        foreach (TextRange current in CollectionsMarshal.AsSpan(_textStack))
        {
            switch (current.Type)
            {
                case TextType.MissingEndTag:
                    sum += GetEndTagCharType(current.GetText(gameString)).Length + 3; // 3 for </>
                    break;
                case TextType.Newline:
                    if (flags.NewLineTag == TagFlag.Include)
                        sum += 4; // <n/>
                    else if (flags.NewLineTag == TagFlag.Eval)
                        sum += 1; // as space " "
                    break;
                case TextType.SpaceTag:
                    if (flags.SpaceTag == TagFlag.Include)
                        sum += 5; // <sp/>
                    else if (flags.SpaceTag == TagFlag.Eval)
                        sum += 1; // as space " "
                    break;
                case TextType.StartTag:
                    if (flags.ColorTags == TagFlag.Include)
                        sum += current.Length + GetFontValueReplacementGrowth(current.GetText(gameString));
                    break;
                case TextType.EndTag:
                    if (flags.ColorTags == TagFlag.Include)
                        sum += current.Length;
                    break;
                case TextType.ScalingTag:
                    if (flags.ScalingTag == TagFlag.Include)
                        sum += current.Length;
                    else if (flags.ScalingTag == TagFlag.Eval)
                        sum += 21 + current.Length; // 21 largest min text
                    break;
                default:
                    sum += current.Length;
                    break;
            }
        }

        return sum;
    }

    private void CopyScalingText(Span<char> buffer, ref int offset, double value)
    {
        // formatted the same way as the gamestrings:
        // dede and frfr have a non-breaking space ( ) before the %,
        // zhcn and zhtw use full-width parentheses with no space before them
        ReadOnlySpan<char> format = _gameStringLocale switch
        {
            StormLocale.ENUS => " (+0.##% per level)",
            StormLocale.DEDE => " (+0.## % pro Stufe)",
            StormLocale.ESES => " (+0.##% por nivel)",
            StormLocale.ESMX => " (+0.##% por nivel)",
            StormLocale.FRFR => " (+0.## % par niveau)",
            StormLocale.ITIT => " (+0.##% per livello)",
            StormLocale.KOKR => " (레벨당 +0.##%)",
            StormLocale.PLPL => " (+0.##% na poziom)",
            StormLocale.PTBR => " (+0.##% por nível)",
            StormLocale.RURU => " (+0.##% за уровень)",
            StormLocale.ZHCN => "（每级+0.##%）",
            StormLocale.ZHTW => "（每級+0.##%）",

            _ => " (+0.##% per level)",
        };

        value.TryFormat(buffer[offset..], out int charsWritten, format, StormLocaleCulture.GetCultureInfo(_gameStringLocale));

        offset += charsWritten;
    }
}
