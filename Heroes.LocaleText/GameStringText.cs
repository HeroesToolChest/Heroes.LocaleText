using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Heroes.LocaleText;

/// <summary>
/// Contains the information for a gamestring.
/// </summary>
public class GameStringText
{
    /// <summary>
    /// The error token.
    /// </summary>
    public const string ErrorToken = "##ERROR##";

    private readonly GameStringParser _descriptionParser;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string? _rawText;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string? _plainText;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string? _plainTextWithNewlines;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string? _plainTextWithScaling;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string? _plainTextWithScalingWithNewlines;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string? _coloredText;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string? _coloredTextWithScaling;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private bool _includeLevelExpressionsInRawText = true;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private bool _includeLevelExpressionsInPlainText = true;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private bool _includeLevelExpressionsInPlainTextWithNewlines = true;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private bool _includeLevelExpressionsInPlainTextWithScaling = true;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private bool _includeLevelExpressionsInPlainTextWithScalingWithNewlines = true;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private bool _includeLevelExpressionsInColoredText = true;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private bool _includeLevelExpressionsInColoredTextWithScaling = true;

    /// <summary>
    /// Initializes a new instance of the <see cref="GameStringText"/> class.
    /// </summary>
    /// <param name="text">A gamestring that has had its data references computed but hasn't been turned into readable text yet. Don't pass in the output of <see cref="PlainText"/> or <see cref="ColoredText"/>.</param>
    /// <param name="gameStringLocale">
    /// The localization of the <paramref name="text"/>. This is just used for the scaling text.
    /// The scaling token (e.g. <c>~~0,04~~</c>) may use this locale's decimal separator or a period, and the scaling text (e.g. <c>(+4% per level)</c>) is written for this locale.
    /// If the scaling tokens only use a period and the scaling text is not needed, then this may be left as the default.
    /// </param>
    /// <param name="extractFontValues">
    /// If <see langword="true"/>, the <c>val</c> values of the style and constant tags are collected in <see cref="FontStyleValues"/> and <see cref="FontConstantValues"/>.
    /// If <see langword="false"/>, the values aren't collected and those properties are <see langword="null"/>. The tags still appear in the output and font value replacements still work.
    /// </param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public GameStringText(string text, StormLocale gameStringLocale = StormLocale.ENUS, bool extractFontValues = false)
    {
        ArgumentNullException.ThrowIfNull(text);

        GameStringLocale = gameStringLocale;
        IsFontValuesExtracted = extractFontValues;

        _descriptionParser = GameStringParser.GetInstance(text, gameStringLocale, extractFontValues);
    }

    /// <summary>
    /// <para>Gets the raw text. Unmatched tags have been fixed and nested tags have been modified into unnested tags.</para>
    /// <para>Contains the xml tags, scaling tokens <c>~~x~~</c>, and newlines <c>&lt;n/&gt;</c>. It can also contain error tokens <c>##ERROR##</c>.</para>
    /// <para>
    /// Tag names are lowercased, extra spaces in tags are removed, the newline tags <c>&lt;n&gt;</c> and <c>&lt;/n&gt;</c> become <c>&lt;n/&gt;</c>, and empty tags are removed.
    /// Any font value replacements are applied.
    /// </para>
    /// <para>
    /// A level expression, a value written as <c>{{value:formula:precision}}</c> for working out the value at a level, is kept as is, unless <see cref="IncludeLevelExpressionsInRawText"/> is <see langword="false"/>.
    /// </para>
    /// <para>
    /// Example:<br/>
    /// Fires a laser that deals &lt;c val="#TooltipNumbers"&gt;200&lt;/c&gt;&lt;c val="#ColorGray"&gt;~~0.04~~&lt;/c&gt; damage.&lt;n/&gt;Does not affect minions.
    /// </para>
    /// </summary>
    public string RawText => _rawText ??= _descriptionParser.GetRawText(_includeLevelExpressionsInRawText);

    /// <summary>
    /// <para>Gets the gamestring as text only.</para>
    /// <para>No xml tags, scaling info, or newlines. Newlines are replaced with a single space.</para>
    /// <para>
    /// Example:<br/>
    /// Fires a laser that deals 200 damage. Does not affect minions.
    /// </para>
    /// </summary>
    public string PlainText => _plainText ??= _descriptionParser.GetPlainText(false, false, _includeLevelExpressionsInPlainText);

    /// <summary>
    /// <para>Gets the gamestring as text only.</para>
    /// <para>Same as <see cref="PlainText"/> but keeps the newlines as <c>&lt;n/&gt;</c> tags.</para>
    /// <para>
    /// Example:<br/>
    /// Fires a laser that deals 200 damage.&lt;n/&gt;Does not affect minions.
    /// </para>
    /// </summary>
    public string PlainTextWithNewlines => _plainTextWithNewlines ??= _descriptionParser.GetPlainText(true, false, _includeLevelExpressionsInPlainTextWithNewlines);

    /// <summary>
    /// <para>Gets the gamestring as text only.</para>
    /// <para>Same as <see cref="PlainText"/> but contains the scaling info <c>(+x% per level)</c>.</para>
    /// <para>
    /// Example:<br/>
    /// Fires a laser that deals 200 (+4% per level) damage. Does not affect minions.
    /// </para>
    /// </summary>
    public string PlainTextWithScaling => _plainTextWithScaling ??= _descriptionParser.GetPlainText(false, true, _includeLevelExpressionsInPlainTextWithScaling);

    /// <summary>
    /// <para>Gets the gamestring as text only.</para>
    /// <para>Same as <see cref="PlainTextWithScaling"/> but keeps the newlines as <c>&lt;n/&gt;</c> tags.</para>
    /// <para>
    /// Example:<br/>
    /// Fires a laser that deals 200 (+4% per level) damage.&lt;n/&gt;Does not affect minions.
    /// </para>
    /// </summary>
    public string PlainTextWithScalingWithNewlines => _plainTextWithScalingWithNewlines ??= _descriptionParser.GetPlainText(true, true, _includeLevelExpressionsInPlainTextWithScalingWithNewlines);

    /// <summary>
    /// <para>Gets the gamestring with xml tags and newlines. Once the tags are rendered, this is what appears in-game for text and tooltips.</para>
    /// <para>No scaling info or error tokens. Any font value replacements are applied.</para>
    /// <para>
    /// Example:<br/>
    /// Fires a laser that deals &lt;c val="#TooltipNumbers"&gt;200&lt;/c&gt; damage.&lt;n/&gt;Does not affect minions.
    /// </para>
    /// </summary>
    public string ColoredText => _coloredText ??= _descriptionParser.GetColoredText(false, _includeLevelExpressionsInColoredText);

    /// <summary>
    /// <para>Gets the gamestring with xml tags, newlines, and scaling info.</para>
    /// <para>Same as <see cref="ColoredText"/> but contains the scaling info <c>(+x% per level)</c>.</para>
    /// <para>
    /// Example:<br/>
    /// Fires a laser that deals &lt;c val="#TooltipNumbers"&gt;200&lt;/c&gt;&lt;c val="#ColorGray"&gt; (+4% per level)&lt;/c&gt; damage.&lt;n/&gt;Does not affect minions.
    /// </para>
    /// </summary>
    public string ColoredTextWithScaling => _coloredTextWithScaling ??= _descriptionParser.GetColoredText(true, _includeLevelExpressionsInColoredTextWithScaling);

    /// <summary>
    /// <para>Gets or sets a value indicating whether <see cref="RawText"/> keeps each level expression, a value written as <c>{{value:formula:precision}}</c>, as is. The default is <see langword="true"/>.</para>
    /// <para>If <see langword="false"/>, only the level expression's value is written, e.g. <c>{{55:scaled(55.3,0.0400390625):0}}</c> becomes <c>55</c>.</para>
    /// </summary>
    public bool IncludeLevelExpressionsInRawText
    {
        get
        {
            return _includeLevelExpressionsInRawText;
        }

        set
        {
            if (_includeLevelExpressionsInRawText == value)
                return;

            _includeLevelExpressionsInRawText = value;
            _rawText = null;
        }
    }

    /// <summary>
    /// <para>Gets or sets a value indicating whether <see cref="PlainText"/> keeps each level expression, a value written as <c>{{value:formula:precision}}</c>, as is. The default is <see langword="true"/>.</para>
    /// <para>If <see langword="false"/>, only the level expression's value is written, e.g. <c>{{55:scaled(55.3,0.0400390625):0}}</c> becomes <c>55</c>.</para>
    /// </summary>
    public bool IncludeLevelExpressionsInPlainText
    {
        get
        {
            return _includeLevelExpressionsInPlainText;
        }

        set
        {
            if (_includeLevelExpressionsInPlainText == value)
                return;

            _includeLevelExpressionsInPlainText = value;
            _plainText = null;
        }
    }

    /// <summary>
    /// <para>Gets or sets a value indicating whether <see cref="PlainTextWithNewlines"/> keeps each level expression, a value written as <c>{{value:formula:precision}}</c>, as is. The default is <see langword="true"/>.</para>
    /// <para>If <see langword="false"/>, only the level expression's value is written, e.g. <c>{{55:scaled(55.3,0.0400390625):0}}</c> becomes <c>55</c>.</para>
    /// </summary>
    public bool IncludeLevelExpressionsInPlainTextWithNewlines
    {
        get
        {
            return _includeLevelExpressionsInPlainTextWithNewlines;
        }

        set
        {
            if (_includeLevelExpressionsInPlainTextWithNewlines == value)
                return;

            _includeLevelExpressionsInPlainTextWithNewlines = value;
            _plainTextWithNewlines = null;
        }
    }

    /// <summary>
    /// <para>Gets or sets a value indicating whether <see cref="PlainTextWithScaling"/> keeps each level expression, a value written as <c>{{value:formula:precision}}</c>, as is. The default is <see langword="true"/>.</para>
    /// <para>If <see langword="false"/>, only the level expression's value is written, e.g. <c>{{55:scaled(55.3,0.0400390625):0}}</c> becomes <c>55</c>.</para>
    /// </summary>
    public bool IncludeLevelExpressionsInPlainTextWithScaling
    {
        get
        {
            return _includeLevelExpressionsInPlainTextWithScaling;
        }

        set
        {
            if (_includeLevelExpressionsInPlainTextWithScaling == value)
                return;

            _includeLevelExpressionsInPlainTextWithScaling = value;
            _plainTextWithScaling = null;
        }
    }

    /// <summary>
    /// <para>Gets or sets a value indicating whether <see cref="PlainTextWithScalingWithNewlines"/> keeps each level expression, a value written as <c>{{value:formula:precision}}</c>, as is. The default is <see langword="true"/>.</para>
    /// <para>If <see langword="false"/>, only the level expression's value is written, e.g. <c>{{55:scaled(55.3,0.0400390625):0}}</c> becomes <c>55</c>.</para>
    /// </summary>
    public bool IncludeLevelExpressionsInPlainTextWithScalingWithNewlines
    {
        get
        {
            return _includeLevelExpressionsInPlainTextWithScalingWithNewlines;
        }

        set
        {
            if (_includeLevelExpressionsInPlainTextWithScalingWithNewlines == value)
                return;

            _includeLevelExpressionsInPlainTextWithScalingWithNewlines = value;
            _plainTextWithScalingWithNewlines = null;
        }
    }

    /// <summary>
    /// <para>Gets or sets a value indicating whether <see cref="ColoredText"/> keeps each level expression, a value written as <c>{{value:formula:precision}}</c>, as is. The default is <see langword="true"/>.</para>
    /// <para>If <see langword="false"/>, only the level expression's value is written, e.g. <c>{{55:scaled(55.3,0.0400390625):0}}</c> becomes <c>55</c>.</para>
    /// </summary>
    public bool IncludeLevelExpressionsInColoredText
    {
        get
        {
            return _includeLevelExpressionsInColoredText;
        }

        set
        {
            if (_includeLevelExpressionsInColoredText == value)
                return;

            _includeLevelExpressionsInColoredText = value;
            _coloredText = null;
        }
    }

    /// <summary>
    /// <para>Gets or sets a value indicating whether <see cref="ColoredTextWithScaling"/> keeps each level expression, a value written as <c>{{value:formula:precision}}</c>, as is. The default is <see langword="true"/>.</para>
    /// <para>If <see langword="false"/>, only the level expression's value is written, e.g. <c>{{55:scaled(55.3,0.0400390625):0}}</c> becomes <c>55</c>.</para>
    /// </summary>
    public bool IncludeLevelExpressionsInColoredTextWithScaling
    {
        get
        {
            return _includeLevelExpressionsInColoredTextWithScaling;
        }

        set
        {
            if (_includeLevelExpressionsInColoredTextWithScaling == value)
                return;

            _includeLevelExpressionsInColoredTextWithScaling = value;
            _coloredTextWithScaling = null;
        }
    }

    /// <summary>
    /// Gets the localization used for the gamestring.
    /// </summary>
    public StormLocale GameStringLocale { get; }

    /// <summary>
    /// Gets a value indicating whether the style and constant tag values are collected, as set by the <c>extractFontValues</c> constructor parameter.
    /// <para>
    /// If <see langword="true"/>, <see cref="FontStyleValues"/> and <see cref="FontConstantValues"/> will not be <see langword="null"/>.
    /// </para>
    /// </summary>
    [MemberNotNullWhen(true, nameof(FontStyleValues), nameof(FontConstantValues))]
    public bool IsFontValuesExtracted { get; }

    /// <summary>
    /// <para>Gets the set of style tag values used in the gamestring. The values are case-sensitive.</para>
    /// <para>The values are the ones the output shows, so any font value replacements, and the <c>hlt-name</c> removals that undo a replacement, are applied.</para>
    /// <para>
    /// Example:<br/>
    /// With &lt;s val="StandardTooltipHeader"&gt;&lt;/s&gt; returns StandardTooltipHeader.
    /// </para>
    /// </summary>
    /// <value>A read-only set of style tag values, or <see langword="null"/> if <see cref="IsFontValuesExtracted"/> is <see langword="false"/>.</value>
    public IReadOnlySet<string>? FontStyleValues => _descriptionParser.StyleTagVariables;

    /// <summary>
    /// <para>Gets the set of constant tag values used in the gamestring. The values are case-sensitive.</para>
    /// <para>The values are the ones the output shows, so any font value replacements, and the <c>hlt-name</c> removals that undo a replacement, are applied.</para>
    /// <para>
    /// Example:<br/>
    /// With &lt;c val="#TooltipNumbers"&gt;&lt;/c&gt; returns #TooltipNumbers.
    /// </para>
    /// </summary>
    /// <value>A read-only set of constant tag values, or <see langword="null"/> if <see cref="IsFontValuesExtracted"/> is <see langword="false"/>.</value>
    public IReadOnlySet<string>? FontConstantValues => _descriptionParser.StyleConstantTagVariables;

    /// <summary>
    /// <para>Adds a dictionary of values that will be replaced by new values. Replaces the <c>val</c> values of either the style or the constant tags, based on <paramref name="fontTagType"/>.</para>
    /// <para>
    /// The replacements show up in <see cref="RawText"/>, <see cref="ColoredText"/>, and <see cref="ColoredTextWithScaling"/>, and the replaced values are listed in <see cref="FontStyleValues"/> or <see cref="FontConstantValues"/>.
    /// The plain text properties have no tags, so they aren't affected.
    /// </para>
    /// </summary>
    /// <param name="fontTagType">The tag type for the replacement of the values.</param>
    /// <param name="preserveValues">If <see langword="true"/>, creates a new <c>hlt-name</c> attribute with the name of the replaced (the original) value. A tag that already has an <c>hlt-name</c> attribute keeps that one instead.</param>
    /// <param name="newValuesByValue">A dictionary of values and their replacement values. The values are matched case-sensitively.</param>
    /// <returns>The current <see cref="GameStringText"/> instance.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="newValuesByValue"/> or one of its replacement values is <see langword="null"/>.</exception>
    public GameStringText AddFontValueReplacements(FontTagType fontTagType, bool preserveValues, IDictionary<string, string> newValuesByValue)
    {
        ArgumentNullException.ThrowIfNull(newValuesByValue);

        foreach ((string value, string replacement) in newValuesByValue)
        {
            ApplyFontValueReplacement(value, replacement, fontTagType, preserveValues);
        }

        ClearDescriptionsCaches();

        return this;
    }

    /// <summary>
    /// <para>Adds a collection of values that will be replaced by new values. Replaces the <c>val</c> values of either the style or the constant tags, based on <paramref name="fontTagType"/>.</para>
    /// <para>
    /// The replacements show up in <see cref="RawText"/>, <see cref="ColoredText"/>, and <see cref="ColoredTextWithScaling"/>, and the replaced values are listed in <see cref="FontStyleValues"/> or <see cref="FontConstantValues"/>.
    /// The plain text properties have no tags, so they aren't affected.
    /// </para>
    /// </summary>
    /// <param name="fontTagType">The tag type for the replacement of the values.</param>
    /// <param name="preserveValues">If <see langword="true"/>, creates a new <c>hlt-name</c> attribute with the name of the replaced (the original) value. A tag that already has an <c>hlt-name</c> attribute keeps that one instead.</param>
    /// <param name="newValuesByValue">A collection of values and their replacement values. The values are matched case-sensitively.</param>
    /// <returns>The current <see cref="GameStringText"/> instance.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="newValuesByValue"/> or one of its values or replacement values is <see langword="null"/>.</exception>
    public GameStringText AddFontValueReplacements(FontTagType fontTagType, bool preserveValues, IEnumerable<(string Value, string Replacement)> newValuesByValue)
    {
        ArgumentNullException.ThrowIfNull(newValuesByValue);

        foreach ((string value, string replacement) in newValuesByValue)
        {
            ApplyFontValueReplacement(value, replacement, fontTagType, preserveValues);
        }

        ClearDescriptionsCaches();

        return this;
    }

    /// <summary>
    /// <para>Adds a collection of values that will be replaced by new values. Replaces the <c>val</c> values of either the style or the constant tags, based on <paramref name="fontTagType"/>.</para>
    /// <para>
    /// The replacements show up in <see cref="RawText"/>, <see cref="ColoredText"/>, and <see cref="ColoredTextWithScaling"/>, and the replaced values are listed in <see cref="FontStyleValues"/> or <see cref="FontConstantValues"/>.
    /// The plain text properties have no tags, so they aren't affected.
    /// </para>
    /// </summary>
    /// <param name="fontTagType">The tag type for the replacement of the values.</param>
    /// <param name="preserveValues">If <see langword="true"/>, creates a new <c>hlt-name</c> attribute with the name of the replaced (the original) value. A tag that already has an <c>hlt-name</c> attribute keeps that one instead.</param>
    /// <param name="newValuesByValue">A collection of values and their replacement values. The values are matched case-sensitively.</param>
    /// <returns>The current <see cref="GameStringText"/> instance.</returns>
    /// <exception cref="ArgumentNullException">One of the values or replacement values is <see langword="null"/>.</exception>
    public GameStringText AddFontValueReplacements(FontTagType fontTagType, bool preserveValues, params ReadOnlySpan<(string Value, string Replacement)> newValuesByValue)
    {
        foreach ((string value, string replacement) in newValuesByValue)
        {
            ApplyFontValueReplacement(value, replacement, fontTagType, preserveValues);
        }

        ClearDescriptionsCaches();

        return this;
    }

    /// <summary>
    /// <para>Adds a value that will be replaced by a new value. Replaces the <c>val</c> value of either the style or the constant tags, based on <paramref name="fontTagType"/>.</para>
    /// <para>
    /// The replacement shows up in <see cref="RawText"/>, <see cref="ColoredText"/>, and <see cref="ColoredTextWithScaling"/>, and the replaced value is listed in <see cref="FontStyleValues"/> or <see cref="FontConstantValues"/>.
    /// The plain text properties have no tags, so they aren't affected.
    /// </para>
    /// </summary>
    /// <param name="value">The value of the <c>val</c> attribute of the tag. It's matched case-sensitively.</param>
    /// <param name="replacement">The new value that will replace <paramref name="value"/>.</param>
    /// <param name="fontTagType">The tag type for the replacement of the <paramref name="value"/>.</param>
    /// <param name="preserveValue">If <see langword="true"/>, creates a new <c>hlt-name</c> attribute with the name of the replaced (the original) <paramref name="value"/>. A tag that already has an <c>hlt-name</c> attribute keeps that one instead.</param>
    /// <returns>The current <see cref="GameStringText"/> instance.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> or <paramref name="replacement"/> is <see langword="null"/>.</exception>
    public GameStringText AddFontValueReplacement(string value, string replacement, FontTagType fontTagType, bool preserveValue = false)
    {
        ApplyFontValueReplacement(value, replacement, fontTagType, preserveValue);

        ClearDescriptionsCaches();

        return this;
    }

    /// <summary>
    /// <para>Removes the <c>hlt-name</c> attribute from the style tags and optionally undoes the replacement of the value for the style tags.</para>
    /// <para>Only the <c>hlt-name</c> attributes that are already in the gamestring are removed. The ones created by font value replacements that preserve the value are kept.</para>
    /// <para>Font value replacements are applied after the removal, to the <c>val</c> value that is left. The order of the calls doesn't matter.</para>
    /// </summary>
    /// <param name="undoFontValueReplacement">If <see langword="true"/>, undoes the replacement of the value for the style tags (it will be set to the removed <c>hlt-name</c> value).</param>
    /// <returns>The current <see cref="GameStringText"/> instance.</returns>
    public GameStringText RemoveHltNameForStyleTags(bool undoFontValueReplacement)
    {
        _descriptionParser.RemoveHltNameFromTags(FontTagType.Style, undoFontValueReplacement);

        ClearDescriptionsCaches();

        return this;
    }

    /// <summary>
    /// <para>Removes the <c>hlt-name</c> attribute from the constant tags and optionally undoes the replacement of the value for the constant tags.</para>
    /// <para>Only the <c>hlt-name</c> attributes that are already in the gamestring are removed. The ones created by font value replacements that preserve the value are kept.</para>
    /// <para>Font value replacements are applied after the removal, to the <c>val</c> value that is left. The order of the calls doesn't matter.</para>
    /// </summary>
    /// <param name="undoFontValueReplacement">If <see langword="true"/>, undoes the replacement of the value for the constant tags (it will be set to the removed <c>hlt-name</c> value).</param>
    /// <returns>The current <see cref="GameStringText"/> instance.</returns>
    public GameStringText RemoveHltNameForConstantTags(bool undoFontValueReplacement)
    {
        _descriptionParser.RemoveHltNameFromTags(FontTagType.Constant, undoFontValueReplacement);

        ClearDescriptionsCaches();

        return this;
    }

    /// <summary>
    /// Returns the same as <see cref="PlainTextWithScaling"/>.
    /// </summary>
    /// <returns>The same as <see cref="PlainTextWithScaling"/>.</returns>
    public override string ToString()
    {
        return PlainTextWithScaling;
    }

    private void ApplyFontValueReplacement(string value, string replacement, FontTagType fontTagType, bool preserveValue)
    {
        // checked here, otherwise a null replacement only fails later when the text is built
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(replacement);

        if (fontTagType == FontTagType.Constant)
            _descriptionParser.AddStyleConstantVarsWithReplacement(value, replacement, preserveValue);
        else if (fontTagType == FontTagType.Style)
            _descriptionParser.AddStyleVarsWithReplacement(value, replacement, preserveValue);
    }

    private void ClearDescriptionsCaches()
    {
        _rawText = null;
        _coloredText = null;
        _coloredTextWithScaling = null;
    }
}
