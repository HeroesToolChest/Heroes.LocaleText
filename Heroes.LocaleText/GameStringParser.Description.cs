using System.Buffers;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Heroes.LocaleText;

/// <content>
/// Building the description text from the text stack.
/// </content>
internal sealed partial class GameStringParser
{
    private static readonly NumberFormatInfo _commaDecimalNumberFormat = NumberFormatInfo.ReadOnly(new NumberFormatInfo() { NumberDecimalSeparator = "," });

    // the value of a level expression {{value:formula:precision}}, the number the tooltip shows
    private static ReadOnlySpan<char> GetLevelExpressionValue(ReadOnlySpan<char> levelExpression)
    {
        ReadOnlySpan<char> content = levelExpression[2..];

        return content[..content.IndexOf(':')];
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
                case TextType.ScalingToken:
                    if (flags.ScalingToken != TagFlag.None && flags.ColorTags == TagFlag.Include && !startTag.IsEmpty)
                    {
                        CopyStartTag(buffer, startTag, ref currentOffset);
                        startTag = [];
                    }

                    if (flags.ScalingToken == TagFlag.Eval && TryParseScalingValue(itemText.Trim('~'), out double scaleValue))
                        CopyScalingText(buffer, ref currentOffset, scaleValue);
                    else if (flags.ScalingToken == TagFlag.Include)
                        CopyIntoBuffer(buffer, ref currentOffset, itemText, false);

                    break;
                case TextType.LevelExpression:
                    // it's the value's text, so it opens the tag it's in
                    if (flags.ColorTags == TagFlag.Include && !startTag.IsEmpty)
                    {
                        CopyStartTag(buffer, startTag, ref currentOffset);
                        startTag = [];
                    }

                    // the formula and precision are for working out the value at a level, without them only the value is written
                    CopyIntoBuffer(buffer, ref currentOffset, flags.LevelExpression == TagFlag.Include ? itemText : GetLevelExpressionValue(itemText), false);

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
                    // an excluded error token doesn't count as text, so a start tag before it stays pending (and is dropped if the tag ends up empty)
                    if (item.Type == TextType.ErrorToken && flags.ErrorToken != TagFlag.Include)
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
                case TextType.ScalingToken:
                    if (flags.ScalingToken == TagFlag.Include)
                        sum += current.Length;
                    else if (flags.ScalingToken == TagFlag.Eval)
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
