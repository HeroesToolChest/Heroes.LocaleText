using System.Buffers;
using System.Runtime.InteropServices;
using ReplacementLookup = System.Collections.Generic.Dictionary<string, (string Value, bool Preserve)>.AlternateLookup<System.ReadOnlySpan<char>>;

namespace Heroes.LocaleText;

/// <content>
/// The font tags, reading and rewriting the val and hlt-name attributes of the style and constant tags.
/// </content>
internal sealed partial class GameStringParser
{
    private const string _hltNameAttribute = "hlt-name=";

    // <s ...> is a style tag and <c ...> is a constant tag
    private static bool TryGetFontTagType(ReadOnlySpan<char> tag, out FontTagType fontTagType)
    {
        if (tag.StartsWith("<s", StringComparison.OrdinalIgnoreCase))
        {
            fontTagType = FontTagType.Style;
            return true;
        }

        if (tag.StartsWith("<c", StringComparison.OrdinalIgnoreCase))
        {
            fontTagType = FontTagType.Constant;
            return true;
        }

        fontTagType = default;
        return false;
    }

    private static ReadOnlySpan<char> GetFontTagVal(ReadOnlySpan<char> tag)
    {
        return GetAttributeValue(tag, "val=");
    }

    private static ReadOnlySpan<char> GetAttributeValue(ReadOnlySpan<char> tag, ReadOnlySpan<char> attributeName)
    {
        // <c val=\"#TooltipNumbers\">
        // <s val=\"StandardTooltipHeader\">
        int indexOfAttributeName = tag.IndexOf(attributeName, StringComparison.OrdinalIgnoreCase);
        if (indexOfAttributeName < 0)
            return [];

        ReadOnlySpan<char> attributeNameSpan = tag[indexOfAttributeName..];

        int startIndexOfQuote = attributeNameSpan.IndexOf('"');
        int endIndexOfQuote = attributeNameSpan[(startIndexOfQuote + 1)..].IndexOf('"');

        if (endIndexOfQuote < 1)
            return []; // no end quote found, return empty

        return attributeNameSpan[(startIndexOfQuote + 1)..(startIndexOfQuote + endIndexOfQuote + 1)].Trim();
    }

    // finds the inside of the val attribute's quotes, skipping over the hlt-name attribute
    private static bool TryGetValValueRange(ReadOnlySpan<char> startTag, int hltNameStart, int hltNameEnd, out int valueStart, out int valueEnd)
    {
        valueStart = 0;
        valueEnd = 0;

        int indexOfVal = startTag[..hltNameStart].IndexOf("val=", StringComparison.OrdinalIgnoreCase);
        if (indexOfVal < 0)
        {
            indexOfVal = startTag[hltNameEnd..].IndexOf("val=", StringComparison.OrdinalIgnoreCase);
            if (indexOfVal < 0)
                return false;

            indexOfVal += hltNameEnd;
        }

        int startIndexOfQuote = startTag[indexOfVal..].IndexOf('"');
        if (startIndexOfQuote < 0)
            return false;

        valueStart = indexOfVal + startIndexOfQuote + 1;

        int endIndexOfQuote = startTag[valueStart..].IndexOf('"');
        if (endIndexOfQuote < 0)
            return false;

        valueEnd = valueStart + endIndexOfQuote;

        // an unquoted val could pick up the quotes of the hlt-name attribute
        return valueEnd <= hltNameStart || valueStart >= hltNameEnd;
    }

    // the val values of the start tags of the font tag type, taken from each start tag as it's written in the output
    private HashSet<string> GetFontValues(FontTagType fontTagType)
    {
        EnsureParsed();

        HashSet<string> fontValues = new(StringComparer.Ordinal);

        if (_isPlainText)
            return fontValues;

        HashSet<string>.AlternateLookup<ReadOnlySpan<char>> fontValuesLookup = fontValues.GetAlternateLookup<ReadOnlySpan<char>>();
        ReadOnlySpan<char> gameString = _description;
        Span<char> stackBuffer = stackalloc char[256];

        foreach (TextRange item in CollectionsMarshal.AsSpan(_textStack))
        {
            if (item.Type != TextType.StartTag)
                continue;

            // <c val=\"#TooltipNumbers\">
            // <s val=\"StandardTooltipHeader\">
            ReadOnlySpan<char> startTag = item.GetText(gameString);

            if (!TryGetFontTagType(startTag, out FontTagType startTagType) || startTagType != fontTagType)
                continue;

            int tagSize = startTag.Length + GetFontValueReplacementGrowth(startTag);

            char[]? rentedBuffer = null;
            Span<char> tagBuffer = tagSize <= stackBuffer.Length ? stackBuffer : (rentedBuffer = ArrayPool<char>.Shared.Rent(tagSize));

            int tagLength = 0;
            CopyStartTag(tagBuffer, startTag, ref tagLength);

            ReadOnlySpan<char> fontTagVal = GetFontTagVal(tagBuffer[..tagLength]);
            if (!fontTagVal.IsEmpty)
                fontValuesLookup.Add(fontTagVal);

            if (rentedBuffer is not null)
                ArrayPool<char>.Shared.Return(rentedBuffer);
        }

        return fontValues;
    }

    private ReplacementLookup? GetReplacements(FontTagType fontTagType) => fontTagType == FontTagType.Style ? _valueByStyleVar : _valueByStyleConstantVar;

    private bool IsHltNameRemoved(FontTagType fontTagType) => fontTagType == FontTagType.Style ? RemoveHltNameFromStyleTags : RemoveHltNameFromConstantTags;

    private bool IsHltNameReplacementUndone(FontTagType fontTagType) => fontTagType == FontTagType.Style ? UndoHltNameReplacementForStyleTags : UndoHltNameReplacementForConstantTags;

    // copies in the start tag with its font value changes, or cleaned up as-is if it has none
    private void CopyStartTag(Span<char> buffer, ReadOnlySpan<char> startTag, ref int currentOffset)
    {
        if (!FontValueCopiedInBuffer(buffer, startTag, ref currentOffset))
            CopyIntoBuffer(buffer, ref currentOffset, startTag, true);
    }

    private bool FontValueCopiedInBuffer(Span<char> buffer, ReadOnlySpan<char> startTag, ref int currentOffset)
    {
        if (!TryGetFontTagType(startTag, out FontTagType fontTagType))
            return false;

        // only the tag type that has hlt-name removal turned on is affected, the other tag type still gets its value replacements
        if (IsHltNameRemoved(fontTagType))
        {
            // removing the hlt-name never makes the tag longer, so it fits in a buffer the length of the tag
            char[]? rentedBuffer = null;
            Span<char> tagBuffer = startTag.Length <= 256 ? stackalloc char[256] : (rentedBuffer = ArrayPool<char>.Shared.Rent(startTag.Length));

            int tagLength = 0;
            bool isHltNameRemoved = HltNameRemovedInBuffer(tagBuffer, startTag, fontTagType, ref tagLength);

            if (isHltNameRemoved)
            {
                // the hlt-name removal goes first, then the replacement is for the val that is left
                ReadOnlySpan<char> tagWithoutHltName = tagBuffer[..tagLength];

                if (!CopiedInFontTagVal(buffer, tagWithoutHltName, fontTagType, ref currentOffset))
                    CopyIntoBuffer(buffer, ref currentOffset, tagWithoutHltName, false);
            }

            if (rentedBuffer is not null)
                ArrayPool<char>.Shared.Return(rentedBuffer);

            if (isHltNameRemoved)
                return true;
        }

        return CopiedInFontTagVal(buffer, startTag, fontTagType, ref currentOffset);
    }

    // the val value that a replacement is looked up by, which is the hlt-name value when the hlt-name removal undoes the replacement
    private ReadOnlySpan<char> GetFontTagValForReplacement(ReadOnlySpan<char> startTag, FontTagType fontTagType)
    {
        if (IsHltNameRemoved(fontTagType) && IsHltNameReplacementUndone(fontTagType))
        {
            ReadOnlySpan<char> hltNameVal = GetAttributeValue(startTag, _hltNameAttribute);

            if (!hltNameVal.IsEmpty)
                return hltNameVal;
        }

        return GetFontTagVal(startTag);
    }

    // removes the hlt-name attribute, and if undoing the replacement then sets the val attribute back to the hlt-name value
    // the attributes can be in any order, and the other attributes are kept
    // <s val=\"123456\" hlt-name=\"StandardTooltipHeader\" otherAtt=\"somevalue\" >
    private bool HltNameRemovedInBuffer(Span<char> buffer, ReadOnlySpan<char> startTag, FontTagType fontTagType, ref int currentOffset)
    {
        int indexOfHltName = startTag.IndexOf(_hltNameAttribute, StringComparison.OrdinalIgnoreCase);
        if (indexOfHltName < 0)
            return false;

        ReadOnlySpan<char> hltNameSpan = startTag[indexOfHltName..];

        int startIndexOfQuote = hltNameSpan.IndexOf('"');
        int endIndexOfQuote = hltNameSpan[(startIndexOfQuote + 1)..].IndexOf('"');

        if (endIndexOfQuote < 0)
            return false;

        // the part that gets removed, which is the hlt-name attribute and the whitespace before it
        int hltNameStart = startTag[..indexOfHltName].TrimEnd().Length;
        int hltNameEnd = indexOfHltName + startIndexOfQuote + endIndexOfQuote + 2;

        int tagStartOffset = currentOffset;

        if (IsHltNameReplacementUndone(fontTagType))
        {
            if (!TryGetValValueRange(startTag, hltNameStart, hltNameEnd, out int valueStart, out int valueEnd))
                return false;

            ReadOnlySpan<char> hltNameValue = hltNameSpan[(startIndexOfQuote + 1)..(startIndexOfQuote + endIndexOfQuote + 1)].Trim();

            // the val value is swapped for the hlt-name value
            if (valueStart < hltNameStart)
            {
                CopyIntoBuffer(buffer, ref currentOffset, startTag[..valueStart], false);
                CopyIntoBuffer(buffer, ref currentOffset, hltNameValue, false);
                CopyIntoBuffer(buffer, ref currentOffset, startTag[valueEnd..hltNameStart], false);
                CopyIntoBuffer(buffer, ref currentOffset, startTag[hltNameEnd..], false);
            }
            else
            {
                CopyIntoBuffer(buffer, ref currentOffset, startTag[..hltNameStart], false);
                CopyIntoBuffer(buffer, ref currentOffset, startTag[hltNameEnd..valueStart], false);
                CopyIntoBuffer(buffer, ref currentOffset, hltNameValue, false);
                CopyIntoBuffer(buffer, ref currentOffset, startTag[valueEnd..], false);
            }
        }
        else
        {
            CopyIntoBuffer(buffer, ref currentOffset, startTag[..hltNameStart], false);
            CopyIntoBuffer(buffer, ref currentOffset, startTag[hltNameEnd..], false);
        }

        // cleaned as a whole, so any spaces left around the removed attribute get collapsed
        currentOffset = tagStartOffset + CleanUpTag(buffer[tagStartOffset..currentOffset]);

        return true;
    }

    // for copy in the replacement value of the font tag, and if preserve is true then also copy in the hlt-name attribute with the original value (unless the tag already has one)
    private bool CopiedInFontTagVal(Span<char> buffer, ReadOnlySpan<char> startTag, FontTagType fontTagType, ref int currentOffset)
    {
        // checked first, so the val isn't searched for when there are no replacements
        if (GetReplacements(fontTagType) is not { } replacements)
            return false;

        // "<s val=\"StandardTooltipHeader\">"
        ReadOnlySpan<char> fontTagVal = GetFontTagVal(startTag);

        if (fontTagVal.IsEmpty || !replacements.TryGetValue(fontTagVal, out (string Value, bool Preserve) newValue))
            return false;

        // fontTagVal is a slice of startTag, so get its exact position.
        startTag.Overlaps(fontTagVal, out int indexOfStyleVar);

        // the closing quote of the val attribute, the tag is kept from there on (e.g. other attributes)
        int indexOfEndQuote = indexOfStyleVar + fontTagVal.Length;
        indexOfEndQuote += startTag[indexOfEndQuote..].IndexOf('"');

        int tagStartOffset = currentOffset;

        // <s val=\"
        CopyIntoBuffer(buffer, ref currentOffset, startTag[..indexOfStyleVar], false);
        CopyIntoBuffer(buffer, ref currentOffset, newValue.Value, false);

        // a tag that already has an hlt-name keeps it instead, since it already has the original value
        if (newValue.Preserve && !startTag.Contains(_hltNameAttribute, StringComparison.OrdinalIgnoreCase))
        {
            // $"\" {_hltNameAttribute}\"{fontTagVal}"
            buffer[currentOffset++] = '"';
            buffer[currentOffset++] = ' ';
            CopyIntoBuffer(buffer, ref currentOffset, _hltNameAttribute, false);
            buffer[currentOffset++] = '"';
            CopyIntoBuffer(buffer, ref currentOffset, fontTagVal, false);
        }

        // \"> or \" otherAtt=\"somevalue\">
        CopyIntoBuffer(buffer, ref currentOffset, startTag[indexOfEndQuote..], false);

        // cleaned as a whole, the same as a tag with no replacement
        currentOffset = tagStartOffset + CleanUpTag(buffer[tagStartOffset..currentOffset]);

        return true;
    }

    // the most that a start tag can grow by from a font value replacement
    private int GetFontValueReplacementGrowth(ReadOnlySpan<char> startTag)
    {
        if (!TryGetFontTagType(startTag, out FontTagType fontTagType) || GetReplacements(fontTagType) is not { } replacements)
            return 0;

        ReadOnlySpan<char> fontTagVal = GetFontTagValForReplacement(startTag, fontTagType); // e.g. #TooltipNumbers

        if (!replacements.TryGetValue(fontTagVal, out (string Value, bool Preserve) newValue))
            return 0;

        int growth = Math.Max(0, newValue.Value.Length - fontTagVal.Length);

        // hlt-name="#TooltipNumbers" +3 for the space and quotes
        if (newValue.Preserve)
            growth += 3 + _hltNameAttribute.Length + fontTagVal.Length;

        return growth;
    }
}
