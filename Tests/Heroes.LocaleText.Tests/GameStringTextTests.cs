namespace Heroes.LocaleText.Tests;

[TestClass]
public class GameStringTextTests
{
    private readonly string _testText = "Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <c val=\"#TooltipNumbers\">125~~0.045~~</c><n/> extra damage every <c val=\"#TooltipNumbers\">2.75</c> seconds.";
    private readonly string _testTextDeDE = "Wirft einen Schneeball, der alle Gegner in einem Bereich trifft. Fügt getroffenen Gegnern <c val=\"bfd4fd\">70~~0.045~~</c> Schaden zu, verlangsamt sie um <c val=\"bfd4fd\">35%</c> und blendet sie <c val=\"bfd4fd\">1,75</c> Sek. lang.";

    [TestMethod]
    public void RawDescription_NullText_ThrowsException()
    {
        // arrange

        // act
        Action act = () => new GameStringText(null!);

        // assert
        Assert.ThrowsExactly<ArgumentNullException>(act);
    }

    [TestMethod]
    public void RawDescription_EmptyText_ReturnsEmptyText()
    {
        // arrange
        GameStringText gameStringText = new(string.Empty);

        // act
        string result = gameStringText.RawText;

        // assert
        Assert.AreEqual(string.Empty, result);
    }

    [TestMethod]
    public void RawDescription_TestText_ReturnsRawText()
    {
        // arrange
        GameStringText gameStringText = new(_testText);

        // act
        string result = gameStringText.RawText;

        // assert
        Assert.AreEqual("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <c val=\"#TooltipNumbers\">125~~0.045~~</c><n/> extra damage every <c val=\"#TooltipNumbers\">2.75</c> seconds.", result);
    }

    [TestMethod]
    public void PlainText_TestText_ReturnsPlainText()
    {
        // arrange
        GameStringText gameStringText = new(_testText);

        // act
        string result = gameStringText.PlainText;

        // assert
        Assert.AreEqual("Every 18 seconds, deals 125  extra damage every 2.75 seconds.", result);
    }

    [TestMethod]
    public void PlainTextWithNewlines_TestText_ReturnsPlainTextWithNewlines()
    {
        // arrange
        GameStringText gameStringText = new(_testText);

        // act
        string result = gameStringText.PlainTextWithNewlines;

        // assert
        Assert.AreEqual("Every 18 seconds, deals 125<n/> extra damage every 2.75 seconds.", result);
    }

    [TestMethod]
    public void PlainTextWithScaling_TestText_ReturnsPlainTextWithScaling()
    {
        // arrange
        GameStringText gameStringText = new(_testText);

        // act
        string result = gameStringText.PlainTextWithScaling;

        // assert
        Assert.AreEqual("Every 18 seconds, deals 125 (+4.5% per level)  extra damage every 2.75 seconds.", result);
    }

    [TestMethod]
    public void PlainTextWithScalingWithNewlines_TestText_ReturnsPlainTextWithScalingWithNewlines()
    {
        // arrange
        GameStringText gameStringText = new(_testText);

        // act
        string result = gameStringText.PlainTextWithScalingWithNewlines;

        // assert
        Assert.AreEqual("Every 18 seconds, deals 125 (+4.5% per level)<n/> extra damage every 2.75 seconds.", result);
    }

    [TestMethod]
    public void ColoredText_TestText_ReturnsColoredText()
    {
        // arrange
        GameStringText gameStringText = new(_testText);

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <c val=\"#TooltipNumbers\">125</c><n/> extra damage every <c val=\"#TooltipNumbers\">2.75</c> seconds.", result);
    }

    [TestMethod]
    public void ColoredText_LangTag_ReturnsColoredText()
    {
        // arrange
        GameStringText gameStringText = new("<lang rule=\"gender\" word=\"%gender%\">Immortal Slayer,Immortal Slayer</lang>");

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("<lang rule=\"gender\" word=\"%gender%\">Immortal Slayer,Immortal Slayer</lang>", result);
    }

    [TestMethod]
    public void ColoredTextWithScaling_TestText_ReturnsColoredTextWithScaling()
    {
        // arrange
        GameStringText gameStringText = new(_testText);

        // act
        string result = gameStringText.ColoredTextWithScaling;

        // assert
        Assert.AreEqual("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <c val=\"#TooltipNumbers\">125 (+4.5% per level)</c><n/> extra damage every <c val=\"#TooltipNumbers\">2.75</c> seconds.", result);
    }

    [TestMethod]
    public void ColoredTextWithScaling_LevelExpressionExcludedAndDeDe_WritesValueAndScalingInLocale()
    {
        // arrange
        GameStringText gameStringText = new("deals <c val=\"#TooltipNumbers\">{{3,75:scaled(2.5,0.044921875)*1.5:2}}<c val=\"#ColorGray\">~~0.045~~</c></c> damage", StormLocale.DEDE)
        {
            IncludeLevelExpressionsInColoredTextWithScaling = false,
        };

        // act
        string result = gameStringText.ColoredTextWithScaling;

        // assert
        Assert.AreEqual("deals <c val=\"#TooltipNumbers\">3,75</c><c val=\"#ColorGray\"> (+4,5 % pro Stufe)</c> damage", result); // a non-breaking space before the %
    }

    [TestMethod]
    public void ColoredTextWithScaling_LevelExpressionExcludedAndFontValueReplacement_RemovesFormulaAndKeepsReplacement()
    {
        // arrange
        GameStringText gameStringText = new("deals <c val=\"#TooltipNumbers\">{{55:scaled(55.3,0.0400390625):0}}<c val=\"#ColorGray\">~~0.04~~</c></c> damage")
        {
            IncludeLevelExpressionsInColoredTextWithScaling = false,
        };
        gameStringText.AddFontValueReplacement("#ColorGray", "#Gray", FontTagType.Constant, true);

        // act
        string resultRaw = gameStringText.RawText;
        string resultColoredTextWithScaling = gameStringText.ColoredTextWithScaling;

        // assert
        Assert.AreEqual("deals <c val=\"#TooltipNumbers\">{{55:scaled(55.3,0.0400390625):0}}</c><c val=\"#Gray\" hlt-name=\"#ColorGray\">~~0.04~~</c> damage", resultRaw);
        Assert.AreEqual("deals <c val=\"#TooltipNumbers\">55</c><c val=\"#Gray\" hlt-name=\"#ColorGray\"> (+4% per level)</c> damage", resultColoredTextWithScaling);
    }

    [TestMethod]
    public void Properties_LevelExpressionByDefault_KeepsFormulaInEveryProperty()
    {
        // arrange
        GameStringText gameStringText = new("deals <c val=\"#TooltipNumbers\">{{55:scaled(55.3,0.0400390625):0}}<c val=\"#ColorGray\">~~0.04~~</c></c> damage<n/>to enemies");

        // act

        // assert
        Assert.IsTrue(gameStringText.IncludeLevelExpressionsInRawText);
        Assert.IsTrue(gameStringText.IncludeLevelExpressionsInPlainText);
        Assert.IsTrue(gameStringText.IncludeLevelExpressionsInPlainTextWithNewlines);
        Assert.IsTrue(gameStringText.IncludeLevelExpressionsInPlainTextWithScaling);
        Assert.IsTrue(gameStringText.IncludeLevelExpressionsInPlainTextWithScalingWithNewlines);
        Assert.IsTrue(gameStringText.IncludeLevelExpressionsInColoredText);
        Assert.IsTrue(gameStringText.IncludeLevelExpressionsInColoredTextWithScaling);
        Assert.AreEqual("deals <c val=\"#TooltipNumbers\">{{55:scaled(55.3,0.0400390625):0}}</c><c val=\"#ColorGray\">~~0.04~~</c> damage<n/>to enemies", gameStringText.RawText);
        Assert.AreEqual("deals {{55:scaled(55.3,0.0400390625):0}} damage to enemies", gameStringText.PlainText);
        Assert.AreEqual("deals {{55:scaled(55.3,0.0400390625):0}} damage<n/>to enemies", gameStringText.PlainTextWithNewlines);
        Assert.AreEqual("deals {{55:scaled(55.3,0.0400390625):0}} (+4% per level) damage to enemies", gameStringText.PlainTextWithScaling);
        Assert.AreEqual("deals {{55:scaled(55.3,0.0400390625):0}} (+4% per level) damage<n/>to enemies", gameStringText.PlainTextWithScalingWithNewlines);
        Assert.AreEqual("deals <c val=\"#TooltipNumbers\">{{55:scaled(55.3,0.0400390625):0}}</c> damage<n/>to enemies", gameStringText.ColoredText);
        Assert.AreEqual("deals <c val=\"#TooltipNumbers\">{{55:scaled(55.3,0.0400390625):0}}</c><c val=\"#ColorGray\"> (+4% per level)</c> damage<n/>to enemies", gameStringText.ColoredTextWithScaling);
    }

    [TestMethod]
    public void Properties_LevelExpressionExcludedFromEveryProperty_OnlyValueWritten()
    {
        // arrange
        GameStringText gameStringText = new("deals <c val=\"#TooltipNumbers\">{{55:scaled(55.3,0.0400390625):0}}<c val=\"#ColorGray\">~~0.04~~</c></c> damage<n/>to enemies")
        {
            IncludeLevelExpressionsInRawText = false,
            IncludeLevelExpressionsInPlainText = false,
            IncludeLevelExpressionsInPlainTextWithNewlines = false,
            IncludeLevelExpressionsInPlainTextWithScaling = false,
            IncludeLevelExpressionsInPlainTextWithScalingWithNewlines = false,
            IncludeLevelExpressionsInColoredText = false,
            IncludeLevelExpressionsInColoredTextWithScaling = false,
        };

        // act

        // assert
        Assert.AreEqual("deals <c val=\"#TooltipNumbers\">55</c><c val=\"#ColorGray\">~~0.04~~</c> damage<n/>to enemies", gameStringText.RawText);
        Assert.AreEqual("deals 55 damage to enemies", gameStringText.PlainText);
        Assert.AreEqual("deals 55 damage<n/>to enemies", gameStringText.PlainTextWithNewlines);
        Assert.AreEqual("deals 55 (+4% per level) damage to enemies", gameStringText.PlainTextWithScaling);
        Assert.AreEqual("deals 55 (+4% per level) damage<n/>to enemies", gameStringText.PlainTextWithScalingWithNewlines);
        Assert.AreEqual("deals <c val=\"#TooltipNumbers\">55</c> damage<n/>to enemies", gameStringText.ColoredText);
        Assert.AreEqual("deals <c val=\"#TooltipNumbers\">55</c><c val=\"#ColorGray\"> (+4% per level)</c> damage<n/>to enemies", gameStringText.ColoredTextWithScaling);
    }

    [TestMethod]
    public void IncludeLevelExpressionsInPlainText_ChangedAfterRead_ClearsOnlyThatCache()
    {
        // arrange
        GameStringText gameStringText = new("deals {{55:scaled(55.3,0.0400390625):0}} damage");
        string firstPlainText = gameStringText.PlainText;
        string firstColoredText = gameStringText.ColoredText;

        // act
        gameStringText.IncludeLevelExpressionsInPlainText = false;
        string secondPlainText = gameStringText.PlainText;
        string secondColoredText = gameStringText.ColoredText;
        gameStringText.IncludeLevelExpressionsInPlainText = true;
        string thirdPlainText = gameStringText.PlainText;

        // assert
        Assert.AreEqual("deals {{55:scaled(55.3,0.0400390625):0}} damage", firstPlainText);
        Assert.AreEqual("deals 55 damage", secondPlainText);
        Assert.AreSame(firstColoredText, secondColoredText);
        Assert.AreEqual("deals {{55:scaled(55.3,0.0400390625):0}} damage", thirdPlainText);
    }

    [TestMethod]
    public void ColoredTextWithScaling_TestTextDeDe_ReturnsColoredTextWithScaling()
    {
        // arrange
        GameStringText gameStringText = new(_testTextDeDE, StormLocale.DEDE);

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("Wirft einen Schneeball, der alle Gegner in einem Bereich trifft. Fügt getroffenen Gegnern <c val=\"bfd4fd\">70</c> Schaden zu, verlangsamt sie um <c val=\"bfd4fd\">35%</c> und blendet sie <c val=\"bfd4fd\">1,75</c> Sek. lang.", result);
    }

    [TestMethod]
    public void PlainTextWithScaling_TestTextDeDeWithCommaScalingValue_ReturnsPlainTextWithScaling()
    {
        // arrange
        GameStringText gameStringText = new(_testTextDeDE.Replace("~~0.045~~", "~~0,045~~", StringComparison.Ordinal), StormLocale.DEDE);

        // act
        string result = gameStringText.PlainTextWithScaling;

        // assert
        Assert.AreEqual("Wirft einen Schneeball, der alle Gegner in einem Bereich trifft. Fügt getroffenen Gegnern 70 (+4,5 % pro Stufe) Schaden zu, verlangsamt sie um 35% und blendet sie 1,75 Sek. lang.", result);
    }

    [TestMethod]
    public void ToString_TestText_ReturnsPlainTextWithScaling()
    {
        // arrange
        GameStringText gameStringText = new(_testText);
        string plainTextWithScaling = gameStringText.PlainTextWithScaling;

        // act
        string result = gameStringText.ToString();

        // assert
        Assert.AreEqual(plainTextWithScaling, result);
    }

    [TestMethod]
    public void GameStringLocale_TestTextDefault_ReturnsStormLocale()
    {
        // arrange
        GameStringText gameStringText = new(_testText);

        // act
        StormLocale result = gameStringText.GameStringLocale;

        // assert
        Assert.AreEqual(StormLocale.ENUS, result);
    }

    [TestMethod]
    public void GameStringLocale_TestTextDeDe_ReturnsStormLocale()
    {
        // arrange
        GameStringText gameStringText = new(_testText, StormLocale.DEDE);

        // act
        StormLocale result = gameStringText.GameStringLocale;

        // assert
        Assert.AreEqual(StormLocale.DEDE, result);
    }

    [TestMethod]
    public void FontStyleVariables_HasStyleVariables_ReturnsVars()
    {
        // arrange
        GameStringText gameStringText = new("<s val=\"StandardTooltipHeader\">Archon </s>", extractFontValues: true);

        // act
        IEnumerable<string>? result = gameStringText.FontStyleValues;

        // assert
        Assert.AreSequenceEqual(
            new List<string>()
            {
                "StandardTooltipHeader",
            },
            result!.ToList(),
            SequenceOrder.InAnyOrder);
    }

    [TestMethod]
    public void FontStyleConstantVariables_HasStyleConstantVariables_ReturnsVars()
    {
        // arrange
        GameStringText gameStringText = new("Every <c val=\"#TooltipNumbers\">18</c> seconds.", extractFontValues: true);

        // act
        IEnumerable<string>? result = gameStringText.FontConstantValues;

        // assert
        Assert.AreSequenceEqual(
            new List<string>()
            {
                "#TooltipNumbers",
            },
            result!.ToList(),
            SequenceOrder.InAnyOrder);
    }

    [TestMethod]
    public void FontStyleVariables_DoesNotHaveStyleVariables_ReturnsEmpty()
    {
        // arrange
        GameStringText gameStringText = new("test text", extractFontValues: true);

        // act
        IEnumerable<string>? result = gameStringText.FontStyleValues;

        // assert
        Assert.IsTrue(gameStringText.IsFontValuesExtracted);
        Assert.AreSequenceEqual(
            new List<string>()
            {
            },
            result!.ToList(),
            SequenceOrder.InAnyOrder);
    }

    [TestMethod]
    public void FontConstantVariables_DoesNotHaveStyleConstantVariables_ReturnsEmpty()
    {
        // arrange
        GameStringText gameStringText = new("test text", extractFontValues: true);

        // act
        IEnumerable<string>? result = gameStringText.FontConstantValues;

        // assert
        Assert.IsTrue(gameStringText.IsFontValuesExtracted);
        Assert.AreSequenceEqual(
            new List<string>()
            {
            },
            result!.ToList(),
            SequenceOrder.InAnyOrder);
    }

    [TestMethod]
    public void FontStyleVariables_ExtractSetToFalse_ReturnsEmpty()
    {
        // arrange
        GameStringText gameStringText = new(_testText, extractFontValues: false);

        // act
        IEnumerable<string>? result = gameStringText.FontStyleValues;

        // assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public void FontConstantVariables_ExtractSetToFalse_ReturnsEmpty()
    {
        // arrange
        GameStringText gameStringText = new(_testText, extractFontValues: false);

        // act
        IEnumerable<string>? result = gameStringText.FontConstantValues;

        // assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public void AddFontVarReplacements_WithDictionaryConstant_ReturnsResultWithReplace()
    {
        // arrange
        GameStringText gameStringText = new("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <c val=\"TooltipNumbers\">125~~0.045~~</c><n/> extra damage every <c val=\"#TooltipOther\">2.75</c> seconds.", extractFontValues: false);

        Dictionary<string, string> keyValuePairs = [];
        keyValuePairs.Add("#TooltipNumbers", "123456");
        keyValuePairs.Add("TooltipNumbers", "123456");
        keyValuePairs.Add("TooltipNumbers2", "222222");
        keyValuePairs.Add("TooltipNumbers3", "333333");

        gameStringText.AddFontValueReplacements(FontTagType.Constant, false, keyValuePairs);

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("Every <c val=\"123456\">18</c> seconds, deals <c val=\"123456\">125</c><n/> extra damage every <c val=\"#TooltipOther\">2.75</c> seconds.", result);
    }

    [TestMethod]
    public void AddFontVarReplacements_WithDictionaryStyle_ReturnsResultWithReplace()
    {
        // arrange
        GameStringText gameStringText = new("<s val=\"StandardTooltipHeader\">Archon </s><n/><s val=\"StandardTooltipDetails2\">Cooldown: </s>", extractFontValues: false);

        Dictionary<string, string> keyValuePairs = [];
        keyValuePairs.Add("StandardTooltipHeader", "123456");
        keyValuePairs.Add("StandardTooltipDetails2", "222222");

        gameStringText.AddFontValueReplacements(FontTagType.Style, false, keyValuePairs);

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("<s val=\"123456\">Archon </s><n/><s val=\"222222\">Cooldown: </s>", result);
    }

    [TestMethod]
    public void AddFontVarReplacements_WithDictionaryConstantPreserve_ReturnsResultWithReplace()
    {
        // arrange
        GameStringText gameStringText = new("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <c val=\"TooltipNumbers\">125~~0.045~~</c><n/> extra damage every <c val=\"#TooltipOther\">2.75</c> seconds.", extractFontValues: false);

        Dictionary<string, string> keyValuePairs = [];
        keyValuePairs.Add("#TooltipNumbers", "123456");
        keyValuePairs.Add("TooltipNumbers", "123456");
        keyValuePairs.Add("TooltipNumbers2", "222222");
        keyValuePairs.Add("TooltipNumbers3", "333333");

        gameStringText.AddFontValueReplacements(FontTagType.Constant, true, keyValuePairs);

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("Every <c val=\"123456\" hlt-name=\"#TooltipNumbers\">18</c> seconds, deals <c val=\"123456\" hlt-name=\"TooltipNumbers\">125</c><n/> extra damage every <c val=\"#TooltipOther\">2.75</c> seconds.", result);
    }

    [TestMethod]
    public void AddFontVarReplacements_WithDictionaryStylePreserve_ReturnsResultWithReplace()
    {
        // arrange
        GameStringText gameStringText = new("<s val=\"StandardTooltipHeader\">Archon </s><n/><s val=\"StandardTooltipDetails2\">Cooldown: </s>", extractFontValues: false);

        Dictionary<string, string> keyValuePairs = [];
        keyValuePairs.Add("StandardTooltipHeader", "123456");
        keyValuePairs.Add("StandardTooltipDetails2", "222222");

        gameStringText.AddFontValueReplacements(FontTagType.Style, true, keyValuePairs);

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("<s val=\"123456\" hlt-name=\"StandardTooltipHeader\">Archon </s><n/><s val=\"222222\" hlt-name=\"StandardTooltipDetails2\">Cooldown: </s>", result);
    }

    [TestMethod]
    public void AddFontVarReplacements_WithTupleConstant_ReturnsResultWithReplace()
    {
        // arrange
        GameStringText gameStringText = new("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <c val=\"#TooltipNumbers\">125~~0.045~~</c><n/> extra damage every <c val=\"#TooltipOther\">2.75</c> seconds.", extractFontValues: false);

        List<(string, string)> values = [];
        values.Add(("#TooltipNumbers", "123456"));
        values.Add(("TooltipNumbers2", "123456"));
        values.Add(("TooltipNumbers3", "123456"));

        gameStringText.AddFontValueReplacements(FontTagType.Constant, false, values);

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("Every <c val=\"123456\">18</c> seconds, deals <c val=\"123456\">125</c><n/> extra damage every <c val=\"#TooltipOther\">2.75</c> seconds.", result);
    }

    [TestMethod]
    public void AddFontVarReplacements_WithTupleStyle_ReturnsResultWithReplace()
    {
        // arrange
        GameStringText gameStringText = new("<s val=\"StandardTooltipHeader\">Archon </s><n/><s val=\"StandardTooltipDetails2\">Cooldown: </s>", extractFontValues: false);

        List<(string, string)> values = [];
        values.Add(("StandardTooltipHeader", "123456"));
        values.Add(("StandardTooltipDetails2", "222222"));

        gameStringText.AddFontValueReplacements(FontTagType.Style, false, values);

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("<s val=\"123456\">Archon </s><n/><s val=\"222222\">Cooldown: </s>", result);
    }

    [TestMethod]
    public void AddFontVarReplacements_WithTupleConstantPreserve_ReturnsResultWithReplace()
    {
        // arrange
        GameStringText gameStringText = new("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <c val=\"#TooltipNumbers\">125~~0.045~~</c><n/> extra damage every <c val=\"#TooltipOther\">2.75</c> seconds.", extractFontValues: false);

        List<(string, string)> values = [];
        values.Add(("#TooltipNumbers", "123456"));
        values.Add(("TooltipNumbers2", "123456"));
        values.Add(("TooltipNumbers3", "123456"));

        gameStringText.AddFontValueReplacements(FontTagType.Constant, true, values);

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("Every <c val=\"123456\" hlt-name=\"#TooltipNumbers\">18</c> seconds, deals <c val=\"123456\" hlt-name=\"#TooltipNumbers\">125</c><n/> extra damage every <c val=\"#TooltipOther\">2.75</c> seconds.", result);
    }

    [TestMethod]
    public void AddFontVarReplacements_WithTupleStylePreserve_ReturnsResultWithReplace()
    {
        // arrange
        GameStringText gameStringText = new("<s val=\"StandardTooltipHeader\">Archon </s><n/><s val=\"StandardTooltipDetails2\">Cooldown: </s>", extractFontValues: false);

        List<(string, string)> values = [];
        values.Add(("StandardTooltipHeader", "123456"));
        values.Add(("StandardTooltipDetails2", "222222"));

        gameStringText.AddFontValueReplacements(FontTagType.Style, true, values);

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("<s val=\"123456\" hlt-name=\"StandardTooltipHeader\">Archon </s><n/><s val=\"222222\" hlt-name=\"StandardTooltipDetails2\">Cooldown: </s>", result);
    }

    [TestMethod]
    public void AddFontVarReplacements_SingleConstant_ReturnsResultWithReplace()
    {
        // arrange
        GameStringText gameStringText = new GameStringText("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <c val=\"#TooltipNumbers\">125~~0.045~~</c><n/> extra damage every <c val=\"#TooltipOther\">2.75</c> seconds.", extractFontValues: false)
            .AddFontValueReplacement("#TooltipNumbers", "123456", FontTagType.Constant);

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("Every <c val=\"123456\">18</c> seconds, deals <c val=\"123456\">125</c><n/> extra damage every <c val=\"#TooltipOther\">2.75</c> seconds.", result);
    }

    [TestMethod]
    public void AddFontVarReplacements_SingleConstantPreserve_ReturnsResultWithReplace()
    {
        // arrange
        GameStringText gameStringText = new GameStringText("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <c val=\"#TooltipNumbers\">125~~0.045~~</c><n/> extra damage every <c val=\"#TooltipOther\">2.75</c> seconds.", extractFontValues: false)
            .AddFontValueReplacement("#TooltipNumbers", "123456", FontTagType.Constant, preserveValue: true);

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("Every <c val=\"123456\" hlt-name=\"#TooltipNumbers\">18</c> seconds, deals <c val=\"123456\" hlt-name=\"#TooltipNumbers\">125</c><n/> extra damage every <c val=\"#TooltipOther\">2.75</c> seconds.", result);
    }

    [TestMethod]
    public void AddFontVarReplacements_SingleStyle_ReturnsResultWithReplace()
    {
        // arrange
        GameStringText gameStringText = new GameStringText("<s val=\"StandardTooltipHeader\">Archon </s><n/><s val=\"StandardTooltipHeader\">Cooldown: </s>", extractFontValues: false)
            .AddFontValueReplacement("StandardTooltipHeader", "123456", FontTagType.Style);

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("<s val=\"123456\">Archon </s><n/><s val=\"123456\">Cooldown: </s>", result);
    }

    [TestMethod]
    public void AddFontVarReplacements_SingleStylePreserve_ReturnsResultWithReplace()
    {
        // arrange
        GameStringText gameStringText = new GameStringText("<s val=\"StandardTooltipHeader\">Archon </s><n/><s val=\"StandardTooltipHeader\">Cooldown: </s>", extractFontValues: false)
            .AddFontValueReplacement("StandardTooltipHeader", "123456", FontTagType.Style, preserveValue: true);

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("<s val=\"123456\" hlt-name=\"StandardTooltipHeader\">Archon </s><n/><s val=\"123456\" hlt-name=\"StandardTooltipHeader\">Cooldown: </s>", result);
    }

    [TestMethod]
    public void AddFontVarReplacements_WithParamsConstant_ReturnsResultWithReplace()
    {
        // arrange
        GameStringText gameStringText = new("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <c val=\"#TooltipNumbers\">125~~0.045~~</c><n/> extra damage every <c val=\"#TooltipOther\">2.75</c> seconds.", extractFontValues: false);

        gameStringText.AddFontValueReplacements(FontTagType.Constant, false, ("#TooltipNumbers", "123456"), ("TooltipNumbers2", "123456"), ("TooltipNumbers3", "123456"));

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("Every <c val=\"123456\">18</c> seconds, deals <c val=\"123456\">125</c><n/> extra damage every <c val=\"#TooltipOther\">2.75</c> seconds.", result);
    }

    [TestMethod]
    public void AddFontVarReplacements_WithParamsStyle_ReturnsResultWithReplace()
    {
        // arrange
        GameStringText gameStringText = new("<s val=\"StandardTooltipHeader\">Archon </s><n/><s val=\"StandardTooltipDetails2\">Cooldown: </s>", extractFontValues: false);

        gameStringText.AddFontValueReplacements(FontTagType.Style, false, ("StandardTooltipHeader", "123456"), ("StandardTooltipDetails2", "222222"));

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("<s val=\"123456\">Archon </s><n/><s val=\"222222\">Cooldown: </s>", result);
    }

    [TestMethod]
    public void AddFontVarReplacements_WithParamsConstantPreserve_ReturnsResultWithReplace()
    {
        // arrange
        GameStringText gameStringText = new("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <c val=\"#TooltipNumbers\">125~~0.045~~</c><n/> extra damage every <c val=\"#TooltipOther\">2.75</c> seconds.", extractFontValues: false);

        List<(string, string)> values = [];
        values.Add(("#TooltipNumbers", "123456"));
        values.Add(("TooltipNumbers2", "123456"));
        values.Add(("TooltipNumbers3", "123456"));

        gameStringText.AddFontValueReplacements(FontTagType.Constant, preserveValues: true, values);

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("Every <c val=\"123456\" hlt-name=\"#TooltipNumbers\">18</c> seconds, deals <c val=\"123456\" hlt-name=\"#TooltipNumbers\">125</c><n/> extra damage every <c val=\"#TooltipOther\">2.75</c> seconds.", result);
    }

    [TestMethod]
    public void AddFontVarReplacements_WithParamsStylePreserve_ReturnsResultWithReplace()
    {
        // arrange
        GameStringText gameStringText = new("<s val=\"StandardTooltipHeader\">Archon </s><n/><s val=\"StandardTooltipDetails2\">Cooldown: </s>", extractFontValues: false);

        List<(string, string)> values = [];
        values.Add(("StandardTooltipHeader", "123456"));
        values.Add(("StandardTooltipDetails2", "222222"));

        gameStringText.AddFontValueReplacements(FontTagType.Style, preserveValues: true, values);

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreEqual("<s val=\"123456\" hlt-name=\"StandardTooltipHeader\">Archon </s><n/><s val=\"222222\" hlt-name=\"StandardTooltipDetails2\">Cooldown: </s>", result);
    }

    [TestMethod]
    public void AddFontVarReplacement_ExtractFontValuesThenAddReplacements_ColorDescriptionsShouldBeUpdated()
    {
        // arrange
        GameStringText gameStringText = new("<s val=\"StandardTooltipHeader\">Archon </s><n/><s val=\"StandardTooltipDetails2\">Cooldown: </s>", extractFontValues: true);
        if (gameStringText.IsFontValuesExtracted)
        {
            // extract
            _ = gameStringText.FontStyleValues.ToList();
        }

        // then add
        gameStringText.AddFontValueReplacement("StandardTooltipHeader", "123456", FontTagType.Style, preserveValue: true);

        // act
        string resultRaw = gameStringText.RawText;
        string resultPlainText = gameStringText.PlainText;
        string resultPlainTextWithScaling = gameStringText.PlainTextWithScaling;
        string resultPlainTextWithNewlines = gameStringText.PlainTextWithNewlines;
        string resultPlainTextWithScalingWithNewlines = gameStringText.PlainTextWithScalingWithNewlines;
        string resultColorText = gameStringText.ColoredText;
        string resultColoredTextWithScaling = gameStringText.ColoredTextWithScaling;

        // assert
        Assert.IsTrue(gameStringText.IsFontValuesExtracted);
        Assert.AreEqual("<s val=\"123456\" hlt-name=\"StandardTooltipHeader\">Archon </s><n/><s val=\"StandardTooltipDetails2\">Cooldown: </s>", resultRaw);
        Assert.AreEqual("Archon  Cooldown: ", resultPlainText);
        Assert.AreEqual("Archon  Cooldown: ", resultPlainTextWithScaling);
        Assert.AreEqual("Archon <n/>Cooldown: ", resultPlainTextWithNewlines);
        Assert.AreEqual("Archon <n/>Cooldown: ", resultPlainTextWithScalingWithNewlines);
        Assert.AreEqual("<s val=\"123456\" hlt-name=\"StandardTooltipHeader\">Archon </s><n/><s val=\"StandardTooltipDetails2\">Cooldown: </s>", resultColorText);
        Assert.AreEqual("<s val=\"123456\" hlt-name=\"StandardTooltipHeader\">Archon </s><n/><s val=\"StandardTooltipDetails2\">Cooldown: </s>", resultColoredTextWithScaling);
    }

    [TestMethod]
    public void AddFontVarReplacement_GetColoredTextThenAddReplacements_ColorTextShouldBeUpdated()
    {
        // arrange
        GameStringText gameStringText = new("<s val=\"StandardTooltipHeader\">Archon </s><n/><s val=\"StandardTooltipDetails2\">Cooldown: </s>", extractFontValues: false);
        string originalColorText = gameStringText.ColoredText;

        // then add
        gameStringText.AddFontValueReplacement("StandardTooltipHeader", "123456", FontTagType.Style, preserveValue: true);

        // act
        string result = gameStringText.ColoredText;

        // assert
        Assert.AreNotEqual(originalColorText, result);
        Assert.AreEqual("<s val=\"123456\" hlt-name=\"StandardTooltipHeader\">Archon </s><n/><s val=\"StandardTooltipDetails2\">Cooldown: </s>", result);
    }

    [TestMethod]
    public void AddFontVarReplacement_PlainTextThenAddReplacements_NoChanges()
    {
        // arrange
        GameStringText gameStringText = new("<s val=\"StandardTooltipHeader\">Archon </s><n/><s val=\"StandardTooltipDetails2\">Cooldown: </s>", extractFontValues: false);
        string originalPlainText = gameStringText.PlainText;
        string originalPlaintTextWithScaling = gameStringText.PlainTextWithScaling;
        string originalPlainTextWithNewlines = gameStringText.PlainTextWithNewlines;
        string originalPlainTextWithScalingWithNewlines = gameStringText.PlainTextWithScalingWithNewlines;

        // then add
        gameStringText.AddFontValueReplacement("StandardTooltipHeader", "123456", FontTagType.Style, preserveValue: true);

        // act
        string result = gameStringText.PlainText;
        string resultPlainTextWithScaling = gameStringText.PlainTextWithScaling;
        string resultPlainTextWithNewlines = gameStringText.PlainTextWithNewlines;
        string resultPlainTextWithScalingWithNewlines = gameStringText.PlainTextWithScalingWithNewlines;

        // assert
        Assert.AreEqual(originalPlainText, result);
        Assert.AreEqual(originalPlaintTextWithScaling, resultPlainTextWithScaling);
        Assert.AreEqual(originalPlainTextWithNewlines, resultPlainTextWithNewlines);
        Assert.AreEqual(originalPlainTextWithScalingWithNewlines, resultPlainTextWithScalingWithNewlines);
    }

    [TestMethod]
    public void FontStyleValues_AddedFontValueReplacement_UpdatedFontStyleValues()
    {
        // arrange
        GameStringText gameStringText = new("Every <c val=\"#TooltipNumbers\">18</c> seconds, <s val=\"StandardTooltipHeader\">Archon </s><n/><s val=\"StandardTooltipDetails2\">Cooldown: </s>", extractFontValues: true);

        List<string> originalFontStyleValues = [.. gameStringText.FontStyleValues!];
        List<string> originalFontConstantValues = [.. gameStringText.FontConstantValues!];

        // then add
        gameStringText.AddFontValueReplacement("StandardTooltipHeader", "123456", FontTagType.Style, preserveValue: true);
        gameStringText.AddFontValueReplacement("#TooltipNumbers", "aaaaaaaa", FontTagType.Constant, preserveValue: true);
        _ = gameStringText.RawText;

        // act
        List<string> fontStyleValues = [.. gameStringText.FontStyleValues!];
        List<string> fontStyleConstantValues = [.. gameStringText.FontConstantValues!];

        // assert
        Assert.HasCount(2, originalFontStyleValues);
        Assert.Contains("StandardTooltipHeader", originalFontStyleValues);
        Assert.Contains("StandardTooltipDetails2", originalFontStyleValues);
        Assert.HasCount(1, originalFontConstantValues);
        Assert.Contains("#TooltipNumbers", originalFontConstantValues);

        Assert.HasCount(2, fontStyleValues);
        Assert.DoesNotContain("StandardTooltipHeader", fontStyleValues);
        Assert.Contains("StandardTooltipDetails2", fontStyleValues);
        Assert.Contains("123456", fontStyleValues);
        Assert.HasCount(1, fontStyleConstantValues);
        Assert.Contains("aaaaaaaa", fontStyleConstantValues);
    }

    [TestMethod]
    public void FontStyleValues_AddedFontValueReplacementBeforeReadingValues_UpdatedFontStyleValues()
    {
        // arrange
        GameStringText gameStringText = new("Every <c val=\"#TooltipNumbers\">18</c> seconds, <s val=\"StandardTooltipHeader\">Archon </s>", extractFontValues: true);

        gameStringText.AddFontValueReplacement("StandardTooltipHeader", "123456", FontTagType.Style, preserveValue: true);
        gameStringText.AddFontValueReplacement("#TooltipNumbers", "aaaaaaaa", FontTagType.Constant, preserveValue: true);

        // act
        List<string> fontStyleValues = [.. gameStringText.FontStyleValues!];
        List<string> fontConstantValues = [.. gameStringText.FontConstantValues!];

        // assert
        Assert.HasCount(1, fontStyleValues);
        Assert.Contains("123456", fontStyleValues);
        Assert.HasCount(1, fontConstantValues);
        Assert.Contains("aaaaaaaa", fontConstantValues);
    }

    [TestMethod]
    public void FontConstantValues_AddedFontValueReplacementForValueNotInText_ValueNotAdded()
    {
        // arrange
        GameStringText gameStringText = new("Every <c val=\"#TooltipNumbers\">18</c> seconds.", extractFontValues: true);
        _ = gameStringText.FontConstantValues!.ToList();

        gameStringText.AddFontValueReplacement("#NotInText", "123456", FontTagType.Constant);

        // act
        List<string> fontConstantValues = [.. gameStringText.FontConstantValues!];

        // assert
        Assert.HasCount(1, fontConstantValues);
        Assert.Contains("#TooltipNumbers", fontConstantValues);
    }

    [TestMethod]
    public void FontConstantValues_SameValueReplacedTwice_ListsLastReplacement()
    {
        // arrange
        GameStringText gameStringText = new("Every <c val=\"#TooltipNumbers\">18</c> seconds.", extractFontValues: true);
        _ = gameStringText.FontConstantValues!.ToList();

        gameStringText
            .AddFontValueReplacement("#TooltipNumbers", "111111", FontTagType.Constant)
            .AddFontValueReplacement("#TooltipNumbers", "222222", FontTagType.Constant);

        // act
        List<string> fontConstantValues = [.. gameStringText.FontConstantValues!];

        // assert
        Assert.AreEqual("Every <c val=\"222222\">18</c> seconds.", gameStringText.ColoredText);
        Assert.HasCount(1, fontConstantValues);
        Assert.Contains("222222", fontConstantValues);
    }

    [TestMethod]
    public void FontConstantValues_ReplacementChained_ListsOnlyWhatTheOutputShows()
    {
        // arrange
        GameStringText gameStringText = new GameStringText("Every <c val=\"aaaaaa\">18</c> seconds, <c val=\"bbbbbb\">5</c> more.", extractFontValues: true)
            .AddFontValueReplacement("aaaaaa", "bbbbbb", FontTagType.Constant);

        // act
        List<string> fontConstantValues = [.. gameStringText.FontConstantValues!];

        // assert
        Assert.AreEqual("Every <c val=\"bbbbbb\">18</c> seconds, <c val=\"bbbbbb\">5</c> more.", gameStringText.ColoredText);
        Assert.HasCount(1, fontConstantValues);
        Assert.Contains("bbbbbb", fontConstantValues);
    }

    [TestMethod]
    [DataRow(true, "StandardTooltipHeader")]
    [DataRow(false, "123456")]
    public void FontStyleValues_RemoveHltNameAfterReadingValues_ListsTheValueTheOutputShows(bool undo, string expectedValue)
    {
        // arrange
        GameStringText gameStringText = new("<s val=\"123456\" hlt-name=\"StandardTooltipHeader\">Archon</s>", extractFontValues: true);
        _ = gameStringText.FontStyleValues!.ToList();

        gameStringText.RemoveHltNameForStyleTags(undo);

        // act
        List<string> fontStyleValues = [.. gameStringText.FontStyleValues!];

        // assert
        Assert.AreEqual($"<s val=\"{expectedValue}\">Archon</s>", gameStringText.ColoredText);
        Assert.HasCount(1, fontStyleValues);
        Assert.Contains(expectedValue, fontStyleValues);
    }

    [TestMethod]
    public void FontStyleValues_RemoveHltNameWithUndoAndReplacement_ListsTheReplacement()
    {
        // arrange
        GameStringText gameStringText = new GameStringText("<s val=\"123456\" hlt-name=\"StandardTooltipHeader\">Archon</s>", extractFontValues: true)
            .RemoveHltNameForStyleTags(true)
            .AddFontValueReplacement("StandardTooltipHeader", "ffffff", FontTagType.Style);

        // act
        List<string> fontStyleValues = [.. gameStringText.FontStyleValues!];
        List<string> fontConstantValues = [.. gameStringText.FontConstantValues!];

        // assert
        Assert.AreEqual("<s val=\"ffffff\">Archon</s>", gameStringText.ColoredText);
        Assert.HasCount(1, fontStyleValues);
        Assert.Contains("ffffff", fontStyleValues);
        Assert.IsEmpty(fontConstantValues);
    }

    [TestMethod]
    public void FontStyleValues_FrenchQuoteAtEndOfCVal_ReturnsFontStyleValue()
    {
        // arrange
        GameStringText gameStringText = new("Attaquer un héros ralenti, immobilisé ou étourdi augmente les dégâts des attaques de base de Grisetête de <c val=\"#TooltipNumbers\">0 %</c> pendant <c val=\"#TooltipNumbers\">0</c> secondes. Ce bonus passe à <c val=\"#TooltipNumbers\">0 %</c> en forme de <c val=\"#ColorViolet »>worgen</c>.", gameStringLocale: StormLocale.DEDE, extractFontValues: true);

        // act
        List<string> originalFontConstantValues = [.. gameStringText.FontConstantValues!];

        // assert
        Assert.HasCount(1, originalFontConstantValues); // only one, the other is broken by the french quote
        Assert.Contains("#TooltipNumbers", originalFontConstantValues);
    }

    [TestMethod]
    [DataRow(true, "<s val=\"StandardTooltipHeader\" otherAtt=\"somevalue\">Archon </s> more text <c val=\"123456\" hlt-name=\"#TooltipNumbers\" otherAtt2=\"somevalue2\">18</c> seconds")]
    [DataRow(false, "<s val=\"123456\" otherAtt=\"somevalue\">Archon </s> more text <c val=\"123456\" hlt-name=\"#TooltipNumbers\" otherAtt2=\"somevalue2\">18</c> seconds")]
    public void FontStyleValues_RemoveHltNameStyleTags_AttributesAreRemoved(bool styleTagsUndo, string result)
    {
        // arrange
        GameStringText gameStringText = new GameStringText("<S  val=\"123456\"  hlt-name=\"StandardTooltipHeader\"  otherAtt=\"somevalue\">Archon </s> more text <c val=\"123456\" hlt-name=\"#TooltipNumbers\" otherAtt2=\"somevalue2\">18</c> seconds")
            .RemoveHltNameForStyleTags(styleTagsUndo);

        // act
        string resultRaw = gameStringText.RawText;

        // assert
        Assert.AreEqual(result, resultRaw);
    }

    [TestMethod]
    [DataRow(true, "<s val=\"123456\" hlt-name=\"StandardTooltipHeader\" otherAtt=\"somevalue\" >Archon </s> more text <c val=\"#TooltipNumbers\" otherAtt2=\"somevalue2\">18</c> seconds")]
    [DataRow(false, "<s val=\"123456\" hlt-name=\"StandardTooltipHeader\" otherAtt=\"somevalue\" >Archon </s> more text <c val=\"123456\" otherAtt2=\"somevalue2\">18</c> seconds")]
    public void FontStyleValues_RemoveHltNameConstantTags_AttributesAreRemoved(bool constantTagsUndo, string result)
    {
        // arrange
        GameStringText gameStringText = new GameStringText("<s val=\"123456\"  hlt-name=\"StandardTooltipHeader\" otherAtt=\"somevalue\" >Archon </s> more text <C val=\"123456\" hlt-name=\"#TooltipNumbers\"  otherAtt2=\"somevalue2\">18</c> seconds")
            .RemoveHltNameForConstantTags(constantTagsUndo);

        // act
        string resultRaw = gameStringText.RawText;

        // assert
        Assert.AreEqual(result, resultRaw);
    }

    [TestMethod]
    [DataRow(true, "<s val=\"StandardTooltipHeader\" otherAtt=\"somevalue\">Archon </s> more text <c val=\"#TooltipNumbers\" otherAtt2=\"somevalue2\">18</c> seconds")]
    [DataRow(false, "<s val=\"123456\" otherAtt=\"somevalue\">Archon </s> more text <c val=\"123456\" otherAtt2=\"somevalue2\">18</c> seconds")]
    public void FontStyleValues_RemoveHltNameAttributes_AttributesAreRemoved(bool undo, string result)
    {
        // arrange
        GameStringText gameStringText = new GameStringText("<S  val=\"123456\"  hlt-name=\"StandardTooltipHeader\"  otherAtt=\"somevalue\">Archon </s> more text <c val=\"123456\" hlt-name=\"#TooltipNumbers\" otherAtt2=\"somevalue2\">18</c> seconds")
            .RemoveHltNameForStyleTags(undo)
            .RemoveHltNameForConstantTags(undo);

        // act
        string resultRaw = gameStringText.RawText;

        // assert
        Assert.AreEqual(result, resultRaw);
    }

    [TestMethod]
    public void AddFontValueReplacement_StyleReplacementWithRemoveHltNameForConstantTags_StyleValueIsReplaced()
    {
        // arrange
        GameStringText gameStringText = new GameStringText("<s val=\"StandardTooltipHeader\">Archon </s> more text <c val=\"123456\" hlt-name=\"#TooltipNumbers\">18</c> seconds")
            .AddFontValueReplacement("StandardTooltipHeader", "654321", FontTagType.Style)
            .RemoveHltNameForConstantTags(false);

        // act
        string resultRaw = gameStringText.RawText;

        // assert
        Assert.AreEqual("<s val=\"654321\">Archon </s> more text <c val=\"123456\">18</c> seconds", resultRaw);
    }

    [TestMethod]
    public void AddFontValueReplacement_ConstantReplacementWithRemoveHltNameForStyleTags_ConstantValueIsReplaced()
    {
        // arrange
        GameStringText gameStringText = new GameStringText("<s val=\"123456\" hlt-name=\"StandardTooltipHeader\">Archon </s> more text <c val=\"#TooltipNumbers\">18</c> seconds")
            .AddFontValueReplacement("#TooltipNumbers", "654321", FontTagType.Constant)
            .RemoveHltNameForStyleTags(true);

        // act
        string resultRaw = gameStringText.RawText;

        // assert
        Assert.AreEqual("<s val=\"StandardTooltipHeader\">Archon </s> more text <c val=\"654321\">18</c> seconds", resultRaw);
    }

    [TestMethod]
    public void AddFontValueReplacement_StyleReplacementWithRemoveHltNameForStyleTagsButHasNoHlt_StyleValueIsReplaced()
    {
        // arrange
        GameStringText gameStringText = new GameStringText("<s val=\"StandardTooltipHeader\">Archon </s> more text")
            .AddFontValueReplacement("StandardTooltipHeader", "654321", FontTagType.Style)
            .RemoveHltNameForStyleTags(false);

        // act
        string resultRaw = gameStringText.RawText;

        // assert
        Assert.AreEqual("<s val=\"654321\">Archon </s> more text", resultRaw);
    }

    [TestMethod]
    public void FontStyleValues_RemoveHltNameStyleTagsButHasNoHlt_NoChange()
    {
        // arrange
        GameStringText gameStringText = new GameStringText("<s val=\"123456\" otherAtt=\"somevalue\">Archon </s> more text <c val=\"123456\" hlt-name=\"#TooltipNumbers\" otherAtt2=\"somevalue2\">18</c> seconds")
            .RemoveHltNameForStyleTags(true);

        // act
        string resultRaw = gameStringText.RawText;

        // assert
        Assert.AreEqual("<s val=\"123456\" otherAtt=\"somevalue\">Archon </s> more text <c val=\"123456\" hlt-name=\"#TooltipNumbers\" otherAtt2=\"somevalue2\">18</c> seconds", resultRaw);
    }

    [TestMethod]
    public void FontStyleValues_RemoveHltNameConstantTagsButHasNoHlt_NoChange()
    {
        // arrange
        GameStringText gameStringText = new GameStringText("<s val=\"123456\" otherAtt=\"somevalue\">Archon </s> more text <c val=\"123456\" otherAtt2=\"somevalue2\">18</c> seconds")
            .RemoveHltNameForConstantTags(true);

        // act
        string resultRaw = gameStringText.RawText;

        // assert
        Assert.AreEqual("<s val=\"123456\" otherAtt=\"somevalue\">Archon </s> more text <c val=\"123456\" otherAtt2=\"somevalue2\">18</c> seconds", resultRaw);
    }

    [TestMethod]
    public void FontStyleValues_RemoveHltNameStyleTagsButHasNoVal_NoChange()
    {
        // arrange
        GameStringText gameStringText = new GameStringText("<s otherAtt=\"somevalue\" hlt-name=\"StandardTooltipHeader\">Archon </s> more text <c val=\"123456\" hlt-name=\"#TooltipNumbers\" otherAtt2=\"somevalue2\">18</c> seconds")
            .RemoveHltNameForStyleTags(true);

        // act
        string resultRaw = gameStringText.RawText;

        // assert
        Assert.AreEqual("<s otherAtt=\"somevalue\" hlt-name=\"StandardTooltipHeader\">Archon </s> more text <c val=\"123456\" hlt-name=\"#TooltipNumbers\" otherAtt2=\"somevalue2\">18</c> seconds", resultRaw);
    }

    [TestMethod]
    [DataRow(true, "<s val=\"StandardTooltipHeader\" otherAtt=\"somevalue\">Archon </s> more text")]
    [DataRow(false, "<s val=\"123456\" otherAtt=\"somevalue\">Archon </s> more text")]
    public void FontStyleValues_RemoveHltNameStyleTagsHltNameBeforeVal_AttributesAreRemoved(bool styleTagsUndo, string result)
    {
        // arrange
        GameStringText gameStringText = new GameStringText("<s hlt-name=\"StandardTooltipHeader\" val=\"123456\" otherAtt=\"somevalue\">Archon </s> more text")
            .RemoveHltNameForStyleTags(styleTagsUndo);

        // act
        string resultRaw = gameStringText.RawText;

        // assert
        Assert.AreEqual(result, resultRaw);
    }

    [TestMethod]
    [DataRow(true, "<c val=\"#TooltipNumbers\" otherAtt=\"somevalue\">18</c> seconds")]
    [DataRow(false, "<c val=\"123456\" otherAtt=\"somevalue\">18</c> seconds")]
    public void FontStyleValues_RemoveHltNameConstantTagsAttributeBetweenValAndHltName_OtherAttributeIsKept(bool constantTagsUndo, string result)
    {
        // arrange
        GameStringText gameStringText = new GameStringText("<c val=\"123456\" otherAtt=\"somevalue\" hlt-name=\"#TooltipNumbers\">18</c> seconds")
            .RemoveHltNameForConstantTags(constantTagsUndo);

        // act
        string resultRaw = gameStringText.RawText;

        // assert
        Assert.AreEqual(result, resultRaw);
    }

    [TestMethod]
    [DataRow(false, "123456", "999999", false, "<s val=\"999999\">Archon</s>")]
    [DataRow(false, "123456", "999999", true, "<s val=\"999999\" hlt-name=\"123456\">Archon</s>")]
    [DataRow(true, "123456", "999999", false, "<s val=\"StandardTooltipHeader\">Archon</s>")]
    [DataRow(true, "StandardTooltipHeader", "999999", false, "<s val=\"999999\">Archon</s>")]
    [DataRow(true, "StandardTooltipHeader", "999999", true, "<s val=\"999999\" hlt-name=\"StandardTooltipHeader\">Archon</s>")]
    [DataRow(true, "StandardTooltipHeader", "a-replacement-value-that-is-longer-than-the-whole-tag", true, "<s val=\"a-replacement-value-that-is-longer-than-the-whole-tag\" hlt-name=\"StandardTooltipHeader\">Archon</s>")]
    public void AddFontValueReplacement_WithRemoveHltNameForStyleTags_ReplacementIsForValLeftAfterRemoval(bool undo, string value, string replacement, bool preserve, string result)
    {
        // arrange
        GameStringText gameStringText = new GameStringText("<s val=\"123456\" hlt-name=\"StandardTooltipHeader\">Archon</s>")
            .AddFontValueReplacement(value, replacement, FontTagType.Style, preserve)
            .RemoveHltNameForStyleTags(undo);

        // act
        string resultColored = gameStringText.ColoredText;

        // assert
        Assert.AreEqual(result, resultColored);
    }

    [TestMethod]
    public void AddFontValueReplacement_WithRemoveHltNameForConstantTagsCalledFirst_SameResult()
    {
        // arrange
        string text = "<c val=\"123456\" hlt-name=\"#TooltipNumbers\">18</c> seconds";

        GameStringText replaceFirst = new GameStringText(text)
            .AddFontValueReplacement("123456", "999999", FontTagType.Constant)
            .RemoveHltNameForConstantTags(false);

        GameStringText removeFirst = new GameStringText(text)
            .RemoveHltNameForConstantTags(false)
            .AddFontValueReplacement("123456", "999999", FontTagType.Constant);

        // act
        string resultReplaceFirst = replaceFirst.ColoredText;
        string resultRemoveFirst = removeFirst.ColoredText;

        // assert
        Assert.AreEqual("<c val=\"999999\">18</c> seconds", resultReplaceFirst);
        Assert.AreEqual(resultReplaceFirst, resultRemoveFirst);
    }
}