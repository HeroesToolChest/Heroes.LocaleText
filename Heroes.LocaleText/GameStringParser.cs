using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using ReplacementLookup = System.Collections.Generic.Dictionary<string, (string Value, bool Preserve)>.AlternateLookup<System.ReadOnlySpan<char>>;

namespace Heroes.LocaleText;

/// <summary>
/// Used for parsing through a gamestring that has been already been xml parsed out and computed for values.
/// </summary>
[SkipLocalsInit]
internal sealed partial class GameStringParser
{
    private static readonly SearchValues<char> _specialChars = SearchValues.Create(['<', '~', '#', '%', '{']);

    // a formula in a level expression {{value:formula:precision}} has operators and parentheses, but none of these
    private static readonly SearchValues<char> _formulaInvalidChars = SearchValues.Create(['<', '>', '{', '}', '~']);

    private readonly string _description;
    private readonly StormLocale _gameStringLocale;
    private readonly char _decimalSeparator;

    // built when first read, and cleared when a replacement or the hlt-name removal changes what the output shows
    private HashSet<string>? _styleTagVariables;
    private HashSet<string>? _styleConstantTagVariables;

    // created on the first parse, and only when the text has something to parse
    private List<TextRange> _textStack = null!;

    private ReplacementLookup? _valueByStyleVar;
    private ReplacementLookup? _valueByStyleConstantVar;

    private bool _isConstructed;
    private bool _isPlainText;

    private GameStringParser(string description, StormLocale gameStringLocale, bool extractFontVars)
    {
        _description = description;
        _gameStringLocale = gameStringLocale;
        _decimalSeparator = GetDecimalSeparator(gameStringLocale);

        ExtractFontVars = extractFontVars;
    }

    // the val values as they appear in the output, so any replacements and hlt-name undos are applied
    public HashSet<string>? StyleTagVariables => ExtractFontVars ? _styleTagVariables ??= GetFontValues(FontTagType.Style) : null;

    public HashSet<string>? StyleConstantTagVariables => ExtractFontVars ? _styleConstantTagVariables ??= GetFontValues(FontTagType.Constant) : null;

    [MemberNotNullWhen(true, nameof(StyleTagVariables), nameof(StyleConstantTagVariables))]
    public bool ExtractFontVars { get; }

    public bool RemoveHltNameFromStyleTags { get; private set; }

    public bool RemoveHltNameFromConstantTags { get; private set; }

    public bool UndoHltNameReplacementForStyleTags { get; private set; }

    public bool UndoHltNameReplacementForConstantTags { get; private set; }

    public static GameStringParser GetInstance(string gameString, StormLocale gameStringLocale = StormLocale.ENUS, bool extractFontVars = false)
    {
        return new GameStringParser(gameString, gameStringLocale, extractFontVars);
    }

    // parses without building an output string
    public void EnsureParsed()
    {
        if (_isConstructed)
            return;

        _isConstructed = true;

        ReadOnlySpan<char> gameString = _description;

        // no special characters, so there's nothing to parse and every output is the original string
        if (!gameString.ContainsAny(_specialChars))
        {
            _isPlainText = true;
            return;
        }

        _textStack = new List<TextRange>(gameString.Length / 10);
        ConstructTextStack(gameString);

        // no tags or special text, so every output is the original string
        _isPlainText = _textStack.Count == 1 &&
            _textStack[0].Type == TextType.Text &&
            _textStack[0].Start == 0 &&
            _textStack[0].Length == gameString.Length;
    }

    public string GetRawText(bool includeLevelExpressions = true)
    {
        return BuildDescription(new GameStringFlags()
        {
            ColorTags = TagFlag.Include,
            ScalingToken = TagFlag.Include,
            NewLineTag = TagFlag.Include,
            ErrorToken = TagFlag.Include,
            SpaceTag = TagFlag.Include,
            LevelExpression = includeLevelExpressions ? TagFlag.Include : TagFlag.None,
        });
    }

    public string GetPlainText(bool includeNewLineTags, bool includeScaling, bool includeLevelExpressions = true)
    {
        return BuildDescription(new GameStringFlags()
        {
            ColorTags = TagFlag.None,
            ScalingToken = includeScaling ? TagFlag.Eval : TagFlag.None,
            NewLineTag = includeNewLineTags ? TagFlag.Include : TagFlag.Eval,
            ErrorToken = TagFlag.None,
            SpaceTag = TagFlag.Eval,
            LevelExpression = includeLevelExpressions ? TagFlag.Include : TagFlag.None,
        });
    }

    public string GetColoredText(bool includeScaling, bool includeLevelExpressions = true)
    {
        return BuildDescription(new GameStringFlags()
        {
            ColorTags = TagFlag.Include,
            ScalingToken = includeScaling ? TagFlag.Eval : TagFlag.None,
            NewLineTag = TagFlag.Include,
            ErrorToken = TagFlag.None,
            SpaceTag = TagFlag.Eval,
            LevelExpression = includeLevelExpressions ? TagFlag.Include : TagFlag.None,
        });
    }

    public void AddStyleVarsWithReplacement(string styleVar, string replacement, bool preserve)
    {
        AddReplacement(ref _valueByStyleVar, styleVar, replacement, preserve);

        _styleTagVariables = null;
    }

    public void AddStyleConstantVarsWithReplacement(string styleConstantVar, string replacement, bool preserve)
    {
        AddReplacement(ref _valueByStyleConstantVar, styleConstantVar, replacement, preserve);

        _styleConstantTagVariables = null;
    }

    public void RemoveHltNameFromTags(FontTagType fontTagType, bool undoReplacement)
    {
        if (fontTagType == FontTagType.Style)
        {
            RemoveHltNameFromStyleTags = true;
            UndoHltNameReplacementForStyleTags = undoReplacement;

            _styleTagVariables = null;
        }
        else if (fontTagType == FontTagType.Constant)
        {
            RemoveHltNameFromConstantTags = true;
            UndoHltNameReplacementForConstantTags = undoReplacement;

            _styleConstantTagVariables = null;
        }
    }

    // kept here instead of read from the CultureInfo, so finding the scaling tokens doesn't need to load any culture data
    internal static char GetDecimalSeparator(StormLocale stormLocale) => stormLocale switch
    {
        StormLocale.DEDE or
        StormLocale.ESES or
        StormLocale.FRFR or
        StormLocale.ITIT or
        StormLocale.PLPL or
        StormLocale.PTBR or
        StormLocale.RURU => ',',

        _ => '.',
    };

    private static void AddReplacement(ref ReplacementLookup? replacements, string value, string replacement, bool preserve)
    {
        replacements ??= new Dictionary<string, (string Value, bool Preserve)>(StringComparer.Ordinal).GetAlternateLookup<ReadOnlySpan<char>>();
        replacements.Value.Dictionary[value] = (replacement, preserve);
    }

    private static void CopyIntoBuffer(Span<char> buffer, ref int offset, ReadOnlySpan<char> item, bool cleanTheTag)
    {
        item.CopyTo(buffer[offset..]);

        if (cleanTheTag)
            offset += CleanUpTag(buffer.Slice(offset, item.Length));
        else
            offset += item.Length;
    }

    // replaces double space or more into single space, and lowercases the tag type
    private static int CleanUpTag(Span<char> text)
    {
        int writeIndex = 0;

        for (int position = 0; position < text.Length; position++)
        {
            if (text[position] == ' ' && writeIndex > 0 && text[writeIndex - 1] == ' ')
                continue; // skip for second consecutive space

            text[writeIndex++] = text[position];
        }

        text = text[..writeIndex];

        Span<char> tagTypeSpan;
        int spaceIndex = text.IndexOf(' ');

        if (spaceIndex > -1)
            tagTypeSpan = text[..spaceIndex].TrimStart('<');
        else
            tagTypeSpan = text.Trim("</>");

        for (int j = 0; j < tagTypeSpan.Length; j++)
            tagTypeSpan[j] = char.ToLowerInvariant(tagTypeSpan[j]);

        return text.Length;
    }

    private static ReadOnlySpan<char> GetEndTagCharType(ReadOnlySpan<char> startTagText)
    {
        // remove the < and > from the start tag
        ReadOnlySpan<char> inner = startTagText[1..^1];

        int spaceIndex = inner.IndexOf(' ');
        return spaceIndex > -1 ? inner[..spaceIndex] : inner;
    }
}
