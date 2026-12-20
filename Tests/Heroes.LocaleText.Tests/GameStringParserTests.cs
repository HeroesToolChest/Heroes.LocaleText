namespace Heroes.LocaleText.Tests;

[TestClass]
public class GameStringParserTests
{
    private readonly string _noTagsDescription = "previous location.";
    private readonly string _normalTagsDescription1 = "Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <c val=\"#TooltipNumbers\">125</c> bonus by <c val=\"#TooltipNumbers\">2</c> seconds.";
    private readonly string _normalTagsDescription2 = "<c val=\"#TooltipQuest\"> Repeatable Quest:</c> Gain<c val=\"#TooltipNumbers\">10</c>";
    private readonly string _extraTagDescription1 = "</w>previous location.";
    private readonly string _extraTagDescription2 = "previous location.</w>";
    private readonly string _extraTagDescription3 = "previous </w>location.";
    private readonly string _extraTagDescription4 = "<li/>previous location.";
    private readonly string _newLineTagDescription1 = "Max Health Bonus: <c val=\"#TooltipNumbers\">0%</c><n/>Health Per Second Bonus: <c val=\"#TooltipNumbers\">0</c>";
    private readonly string _newLineTagDescription2 = "Max Health Bonus: <c val=\"#TooltipNumbers\">0%</c><n/><n/>Health Per Second Bonus: <c val=\"#TooltipNumbers\">0</c>";
    private readonly string _selfCloseTagDescription1 = "<img path=\"sdf\"/>previous location.";
    private readonly string _selfCloseTagDescription2 = "previous<img path=\"sdf\"/>";
    private readonly string _selfCloseTagDescription3 = "previous<img path=\"sdf\"/><c val=\"#TooltipQuest\"> Repeatable Quest:</c>";
    private readonly string _selfCloseTagDescription4 = "previous<c val=\"#TooltipQuest\"> Repeatable Quest:</c><img path=\"sdf\"/>";
    private readonly string _duplicateTagsDescription1 = "<c val=\"#TooltipQuest\"> Repeatable Quest:</c> Gain<c val=\"#TooltipNumbers\">10</c></c>";
    private readonly string _duplicateTagsDescription2 = "<c val=\"#TooltipQuest\"> Repeatable Quest:</c></c> Gain<c val=\"#TooltipNumbers\">10</c></c>";
    private readonly string _spaceTagNormalDescription1 = "Temps de recharge : 20 secondes";
    private readonly string _spaceTagNormalDescription2 = "À distance ";
    private readonly string _spaceTagNormalDescription3 = " À distance";
    private readonly string _spaceTagNormalDescription4 = " À distance";
    private readonly string _spaceTagNormalDescription5 = " À distance";
    private readonly string _spaceTagDescription1 = "Temps de recharge :<sp/>20 secondes";
    private readonly string _spaceTagDescription2 = "À distance<sp/>";
    private readonly string _spaceTagDescription3 = "<sp/>À distance";
    private readonly string _spaceTagDescription4 = "</sp>À distance";
    private readonly string _spaceTagDescription5 = "<sp>À distance";
    private readonly string _scaleTokenDescription1 = "aa ~~0.045~~ bb";
    private readonly string _specialCase1 = ":<3z:";
    private readonly string _specialCase2 = "<c val=\"#TooltipNumbers\">:<3z:</c>";
    private readonly string _doubleLessThanCharacter = "Mana.<n/></n><<img path=\"@UI/StormTalentInTextQuestIcon\"/>";
    private readonly string _doubleLessThanCharacterCorrected = "Mana.<n/><n/><<img path=\"@UI/StormTalentInTextQuestIcon\"/>";
    private readonly string _doubleLessThanCharacterWithSpace = "Mana.<n/></n>< <img path=\"@UI/StormTalentInTextQuestIcon\"/>";
    private readonly string _doubleLessThanCharacterWithSpaceCorrected = "Mana.<n/><n/>< <img path=\"@UI/StormTalentInTextQuestIcon\"/>";

    // Convert newline tags </n>, <n> to <n/>
    private readonly string _convertNewLineTagDescription1 = "Max Health Bonus: <c val=\"#TooltipNumbers\">0%</c></n>Health Per Second Bonus: <c val=\"#TooltipNumbers\">0</c>";
    private readonly string _convertNewLineTagDescription1Corrected = "Max Health Bonus: <c val=\"#TooltipNumbers\">0%</c><n/>Health Per Second Bonus: <c val=\"#TooltipNumbers\">0</c>";
    private readonly string _convertNewLineTagDescription2 = "Max Health Bonus: <c val=\"#TooltipNumbers\">0%</c></n></n>Health Per Second Bonus: <c val=\"#TooltipNumbers\">0</c>";
    private readonly string _convertNewLineTagDescription2Corrected = "Max Health Bonus: <c val=\"#TooltipNumbers\">0%</c><n/><n/>Health Per Second Bonus: <c val=\"#TooltipNumbers\">0</c>";
    private readonly string _convertNewLineTagDescription3 = "Max Health Bonus: <c val=\"#TooltipNumbers\">0%</c></n></n>Health Per Second Bonus: <c val=\"#TooltipNumbers\">0</c></n>";
    private readonly string _convertNewLineTagDescription3Corrected = "Max Health Bonus: <c val=\"#TooltipNumbers\">0%</c><n/><n/>Health Per Second Bonus: <c val=\"#TooltipNumbers\">0</c><n/>";
    private readonly string _convertNewLineTagDescription4 = "Tyrael's death timer by 10% per enemy Hero hit.<n/><n>Archangel's Wrath reduces nearby enemy Heroes' damage.";
    private readonly string _convertNewLineTagDescription4Corrected = "Tyrael's death timer by 10% per enemy Hero hit.<n/><n/>Archangel's Wrath reduces nearby enemy Heroes' damage.";

    // Case tags
    private readonly string _upperCaseTagDescription1 = "<C val=\"#TooltipQuest\"> Repeatable Quest:</C> Gain<C val=\"#TooltipNumbers\">10</c>";
    private readonly string _upperCaseTagDescription1Corrected = "<c val=\"#TooltipQuest\"> Repeatable Quest:</c> Gain<c val=\"#TooltipNumbers\">10</c>";

    // space in tags
    private readonly string _extraSpacesTagDescription1 = "<c  val=\"#TooltipQuest\"> Repeatable Quest:</c> Gain<c val=\"#TooltipNumbers\">10</c>";
    private readonly string _extraSpacesTagDescription2 = "<c     val=\"#TooltipQuest\"> Repeatable Quest:</c> Gain<c val=\"#TooltipNumbers\">10</c>";

    // Empty text tags
    private readonly string _emptyTagsDescription1 = "<c val=\"#TooltipQuest\"></c><c val=\"#TooltipNumbers\"></c>";
    private readonly string _emptyTagsDescription1Corrected = string.Empty;
    private readonly string _emptyTagsDescription2 = "test1<c val=\"#TooltipQuest\">test2</c>test3 <c val=\"#TooltipNumbers\"></c>";
    private readonly string _emptyTagsDescription2Corrected = "test1<c val=\"#TooltipQuest\">test2</c>test3 ";
    private readonly string _emptyTagsDescription3 = "<c val=\"#TooltipQuest\"></C>test1<c val=\"#TooltipQuest\">test2</c>test3 <c val=\"#TooltipNumbers\"></c>";
    private readonly string _emptyTagsDescription3Corrected = "test1<c val=\"#TooltipQuest\">test2</c>test3 ";

    // nested tags
    private readonly string _nestedTagDescription1 = "<c val=\"FF8000\">Gain <c val=\"#TooltipNumbers\">30%</c> points</c>";
    private readonly string _nestedTagDescription1Corrected = "<c val=\"FF8000\">Gain </c><c val=\"#TooltipNumbers\">30%</c><c val=\"FF8000\"> points</c>";
    private readonly string _nestedTagDescription2 = "<c val=\"FF8000\">Gain <c val=\"#TooltipNumbers\">30%</c> points <c val=\"#TooltipNumbers\">30%</c> charges</c>";
    private readonly string _nestedTagDescription2Corrected = "<c val=\"FF8000\">Gain </c><c val=\"#TooltipNumbers\">30%</c><c val=\"FF8000\"> points </c><c val=\"#TooltipNumbers\">30%</c><c val=\"FF8000\"> charges</c>";
    private readonly string _nestedTagDescription3 = "<c val=\"FF8000\"><c val=\"#TooltipNumbers\"></c></c>";
    private readonly string _nestedTagDescription3Corrected = string.Empty;
    private readonly string _nestedTagDescription4 = "<c val=\"FF8000\">45%<c val=\"#TooltipNumbers\"></c></c>";
    private readonly string _nestedTagDescription4Corrected = "<c val=\"FF8000\">45%</c>";
    private readonly string _nestedTagDescription5 = "<s val=\"StandardTooltipHeader\">Overdrive</s><n/><s val=\"StandardTooltipDetails\">Cooldown: 10 seconds</n></n><s val=\"StandardTooltipDetails\">Activate: <s val=\"StandardTooltip\">Increases ability power by 30% and Mana costs for abilities by 50% for 5 seconds.";
    private readonly string _nestedTagDescription5Corrected = "<s val=\"StandardTooltipHeader\">Overdrive</s><n/><s val=\"StandardTooltipDetails\">Cooldown: 10 seconds</s><n/><n/><s val=\"StandardTooltipDetails\">Activate: </s><s val=\"StandardTooltip\">Increases ability power by 30% and Mana costs for abilities by 50% for 5 seconds.</s>";

    // nested new line
    private readonly string _nestedNewLineTagDescription1 = "Max Health Bonus: <c val=\"#TooltipNumbers\">0%<n/>5%</c>Health <c val=\"#TooltipNumbers\">0</c>"; // new line between c tags
    private readonly string _nestedNewLineTagDescription1Corrected = "Max Health Bonus: <c val=\"#TooltipNumbers\">0%</c><n/><c val=\"#TooltipNumbers\">5%</c>Health <c val=\"#TooltipNumbers\">0</c>";
    private readonly string _nestedNewLineTagDescription2 = "Max Health Bonus: <c val=\"#TooltipNumbers\">0%<n/></c>Health <c val=\"#TooltipNumbers\">0</c>";
    private readonly string _nestedNewLineTagDescription2Corrected = "Max Health Bonus: <c val=\"#TooltipNumbers\">0%</c><n/>Health <c val=\"#TooltipNumbers\">0</c>";

    // broken tags
    private readonly string _incompleteTagDescription1 = "Max Health Bonus: <c val=\"#TooltipNumbers\"0%</c>";
    private readonly string _incompleteTagDescription1Corrected = "Max Health Bonus: <c val=\"#TooltipNumbers\"0%"; // no start (valid) start tag, only self closing tag so it gets removed
    private readonly string _incompleteTagDescription2 = "Max Health Bonus: <c val=\"#TooltipNumbers\">0%/c>";
    private readonly string _incompleteTagDescription2Corrected = "Max Health Bonus: <c val=\"#TooltipNumbers\">0%/c></c>"; // broken end tag, so add the end tag to close the start tag
    private readonly string _incompleteTagDescription3 = "previous <w>location.";
    private readonly string _incompleteTagDescription3Corrected = "previous <w>location.</w>";
    private readonly string _incompleteTagDescription4 = "previous <w><a>location.";
    private readonly string _incompleteTagDescription4Corrected = "previous <a>location.</a>";
    private readonly string _incompleteTagDescription5 = "previous <w>test<a>location.<";
    private readonly string _incompleteTagDescription5Corrected = "previous <w>test</w><a>location.<</a>";

    // real descriptions
    private readonly string _diabloBlackSoulstone = "<img path=\"@UI/StormTalentInTextQuestIcon\" alignment=\"uppermiddle\" color=\"B48E4C\" width=\"20\" height=\"22\"/><c val=\"#TooltipQuest\">Repeatable Quest:</c> Gain <c val=\"#TooltipNumbers\">10</c> Souls per Hero killed and <c val=\"#TooltipNumbers\">1</c> Soul per Minion, up to <c val=\"#TooltipNumbers\">100</c>. For each Soul, gain <c val=\"#TooltipNumbers\">0.4%</w></c> maximum Health. If Diablo has <c val=\"#TooltipNumbers\">100</c> Souls upon dying, he will resurrect in <c val=\"#TooltipNumbers\">5</c> seconds but lose <c val=\"#TooltipNumbers\">100</c> Souls.";
    private readonly string _diabloBlackSoulstoneCorrected = "<img path=\"@UI/StormTalentInTextQuestIcon\" alignment=\"uppermiddle\" color=\"B48E4C\" width=\"20\" height=\"22\"/><c val=\"#TooltipQuest\">Repeatable Quest:</c> Gain <c val=\"#TooltipNumbers\">10</c> Souls per Hero killed and <c val=\"#TooltipNumbers\">1</c> Soul per Minion, up to <c val=\"#TooltipNumbers\">100</c>. For each Soul, gain <c val=\"#TooltipNumbers\">0.4%</c> maximum Health. If Diablo has <c val=\"#TooltipNumbers\">100</c> Souls upon dying, he will resurrect in <c val=\"#TooltipNumbers\">5</c> seconds but lose <c val=\"#TooltipNumbers\">100</c> Souls.";
    private readonly string _dvaMechSelfDestruct = "Eject from the Mech, setting it to self-destruct after <c val=\"#TooltipNumbers\">4</c> seconds. Deals <c val=\"#TooltipNumbers\">400</c> to <c val=\"#TooltipNumbers\">1200</c> damage in a large area, depending on distance from center. Only deals <c val=\"#TooltipNumbers\">50%</c> damage against Structures.</n></n><c val=\"FF8000\">Gain <c val=\"#TooltipNumbers\">1%</c> Charge for every <c val=\"#TooltipNumbers\">2</c> seconds spent Basic Attacking, and <c val=\"#TooltipNumbers\">30%</c> Charge per <c val=\"#TooltipNumbers\">100%</c> of Mech Health lost.</c>";
    private readonly string _dvaMechSelfDestructCorrected = "Eject from the Mech, setting it to self-destruct after <c val=\"#TooltipNumbers\">4</c> seconds. Deals <c val=\"#TooltipNumbers\">400</c> to <c val=\"#TooltipNumbers\">1200</c> damage in a large area, depending on distance from center. Only deals <c val=\"#TooltipNumbers\">50%</c> damage against Structures.<n/><n/><c val=\"FF8000\">Gain </c><c val=\"#TooltipNumbers\">1%</c><c val=\"FF8000\"> Charge for every </c><c val=\"#TooltipNumbers\">2</c><c val=\"FF8000\"> seconds spent Basic Attacking, and </c><c val=\"#TooltipNumbers\">30%</c><c val=\"FF8000\"> Charge per </c><c val=\"#TooltipNumbers\">100%</c><c val=\"FF8000\"> of Mech Health lost.</c>";
    private readonly string _valeeraCheapShot = "Deal <c val=\"#TooltipNumbers\">30</c> damage to an enemy, Stun them for <c val=\"#TooltipNumbers\">0.75</c> seconds, and Blind them for <c val=\"#TooltipNumbers\">2</c> seconds once Cheap Shot's Stun expires.<n/><n/><c val=\"#GlowColorRed\">Awards 1 Combo Point.</c><n/><n/><c val=\"#ColorViolet\">Unstealth: Blade Flurry<n/></c>Deal damage in an area around Valeera.";
    private readonly string _valeeraCheapShotCorrected = "Deal <c val=\"#TooltipNumbers\">30</c> damage to an enemy, Stun them for <c val=\"#TooltipNumbers\">0.75</c> seconds, and Blind them for <c val=\"#TooltipNumbers\">2</c> seconds once Cheap Shot's Stun expires.<n/><n/><c val=\"#GlowColorRed\">Awards 1 Combo Point.</c><n/><n/><c val=\"#ColorViolet\">Unstealth: Blade Flurry</c><n/>Deal damage in an area around Valeera.";
    private readonly string _crusaderPunish = "Step forward dealing <c val=\"#TooltipNumbers\">113</c> damage and Slowing enemies by <c val=\"#TooltipNumbers\">60%</c> decaying over <c val=\"#TooltipNumbers\">2</c> seconds.";
    private readonly string _crusaderPunishSame = "Step forward dealing <c val=\"#TooltipNumbers\">113</c> damage and Slowing enemies by <c val=\"#TooltipNumbers\">60%</c> decaying over <c val=\"#TooltipNumbers\">2</c> seconds.";
    private readonly string _meiSnowBlindDeDE = "Wirft einen Schneeball, der alle Gegner in einem Bereich trifft. Fügt getroffenen Gegnern <c val=\"bfd4fd\">70~~0.045~~</c> Schaden zu, verlangsamt sie um <c val=\"bfd4fd\">35%</c> und blendet sie <c val=\"bfd4fd\">1,75</c> Sek. lang.";
    private readonly string _meiSnowBlindDeDECorrected = "Wirft einen Schneeball, der alle Gegner in einem Bereich trifft. Fügt getroffenen Gegnern <c val=\"bfd4fd\">70~~0.045~~</c> Schaden zu, verlangsamt sie um <c val=\"bfd4fd\">35%</c> und blendet sie <c val=\"bfd4fd\">1,75</c> Sek. lang.";

    // plain text
    private readonly string _plainText1 = "Gain 30% points"; // NestedTagDescription1
    private readonly string _plainText2 = "Max Health Bonus: 0% Health 0"; // NestedNewLineTagDescription2Corrected
    private readonly string _plainText3 = "Deal 30 damage to an enemy, Stun them for 0.75 seconds, and Blind them for 2 seconds once Cheap Shot's Stun expires.  Awards 1 Combo Point.  Unstealth: Blade Flurry Deal damage in an area around Valeera."; // ValeeraCheapShotCorrected
    private readonly string _plainText4 = "<c val=\"#TooltipNumbers\">100~~0.04~~</c> damage per second<n/>";
    private readonly string _plainText4Corrected = "100 damage per second ";
    private readonly string _plainText5 = "<c val=\"#TooltipNumbers\">100~~0.04~~</c> damage per second ~~0.05~~";
    private readonly string _plainText5Corrected = "100 damage per second ";
    private readonly string _plainText6 = "<c val=\"#TooltipNumbers\">100~~no-scale~~</c> damage per second ~~0.05~~";
    private readonly string _plainText6Corrected = "100~~no-scale~~ damage per second ";
    private readonly string _plainTextMeiSnowBlindDeDECorrected = "Wirft einen Schneeball, der alle Gegner in einem Bereich trifft. Fügt getroffenen Gegnern 70 Schaden zu, verlangsamt sie um 35% und blendet sie 1,75 Sek. lang.";
    private readonly string _plainTextWithImg = "<img path=\"@UI/StormTalentInTextQuestIcon\" alignment=\"uppermiddle\" color=\"B48E4C\" width=\"20\" height=\"22\"/><c val=\"#TooltipQuest\">Repeatable Quest:</c>";
    private readonly string _plainTextWithImgCorrected = "Repeatable Quest:";
    private readonly string _plainTextCustomScalingTag = "Deal <c val=\"#TooltipNumbers\">135<c val=\"#ColorGray\">~~0.05~~</c></c> damage to enemies in the area.";
    private readonly string _plainTextCustomScalingTagCorrected = "Deal 135 damage to enemies in the area.";

    // plain text with newlines
    private readonly string _plainTextNewline1 = "Max Health Bonus: 0%<n/>5%Health 0"; // NestedNewLineTagDescription1Corrected
    private readonly string _plainTextNewline2 = "Deal 30 damage to an enemy, Stun them for 0.75 seconds, and Blind them for 2 seconds once Cheap Shot's Stun expires.<n/><n/>Awards 1 Combo Point.<n/><n/>Unstealth: Blade Flurry<n/>Deal damage in an area around Valeera."; // ValeeraCheapShotCorrected
    private readonly string _plainTextNewline3 = "<c val=\"#TooltipNumbers\">100~~0.04~~</c><n/> damage per second ~~0.05~~";
    private readonly string _plainTextNewline3Corrected = "100<n/> damage per second ";

    // plain text with scaling
    private readonly string _plainTextScaling1 = "<c val=\"#TooltipNumbers\">120~~0.04~~</c><n/> damage per second";
    private readonly string _plainTextScaling1Corrected = "120 (+4% per level)  damage per second";
    private readonly string _plainTextScaling2 = "<c val=\"#TooltipNumbers\">120~~0.05~~</c> damage per second ~~0.035~~<n/>";
    private readonly string _plainTextScaling2Corrected = "120 (+5% per level) damage per second  (+3.5% per level) ";
    private readonly string _plainTextScalingMeiSnowBlindDeDECorrected = "Wirft einen Schneeball, der alle Gegner in einem Bereich trifft. Fügt getroffenen Gegnern 70 (+4,5 % pro Stufe) Schaden zu, verlangsamt sie um 35% und blendet sie 1,75 Sek. lang.";
    private readonly string _plainTextScalingCustomScalingTag = "Deal <c val=\"#TooltipNumbers\">135<c val=\"#ColorGray\">~~0.05~~</c></c> damage to enemies in the area.";
    private readonly string _plainTextScalingCustomScalingTagCorrected = "Deal 135 (+5% per level) damage to enemies in the area.";

    // plain text with scaling newlines
    private readonly string _plainTextScalingNewline1 = "<c val=\"#TooltipNumbers\">120~~0.04~~</c><n/> damage per second";
    private readonly string _plainTextScalingNewline1Corrected = "120 (+4% per level)<n/> damage per second";
    private readonly string _plainTextScalingNewline2 = "<c val=\"#TooltipNumbers\">120~~0.05~~</c> damage per <n/> second ~~0.035~~";
    private readonly string _plainTextScalingNewline2Corrected = "120 (+5% per level) damage per <n/> second  (+3.5% per level)";

    // colored text
    private readonly string _coloredText1 = "<c val=\"#TooltipNumbers\">100~~0.04~~</c><n/> damage per second<n/>";
    private readonly string _coloredText1Corrected = "<c val=\"#TooltipNumbers\">100</c><n/> damage per second<n/>";
    private readonly string _coloredText2 = "<c val=\"#TooltipNumbers\">100~~0.04~~</c> damage per second ~~0.05~~";
    private readonly string _coloredText2Corrected = "<c val=\"#TooltipNumbers\">100</c> damage per second ";
    private readonly string _coloredTextWithImg = "<img path=\"@UI/StormTalentInTextQuestIcon\" alignment=\"uppermiddle\" color=\"B48E4C\" width=\"20\" height=\"22\"/><c val=\"#TooltipQuest\">Repeatable Quest:</c>";
    private readonly string _coloredTextWithImgCorrected = "<img path=\"@UI/StormTalentInTextQuestIcon\" alignment=\"uppermiddle\" color=\"B48E4C\" width=\"20\" height=\"22\"/><c val=\"#TooltipQuest\">Repeatable Quest:</c>";
    private readonly string _coloredTextCustomScalingTag = "Deal <c val=\"#TooltipNumbers\">135<c val=\"#ColorGray\">~~0.05~~</c></c> damage to enemies in the area.";
    private readonly string _coloredTextCustomScalingTagCorrected = "Deal <c val=\"#TooltipNumbers\">135</c> damage to enemies in the area.";

    // colored text with scaling
    private readonly string _coloredTextScaling1 = "<c val=\"#TooltipNumbers\">100~~0.04~~</c><n/> damage per second<n/>";
    private readonly string _coloredTextScaling1Corrected = "<c val=\"#TooltipNumbers\">100 (+4% per level)</c><n/> damage per second<n/>";
    private readonly string _coloredTextScaling2 = "<c val=\"#TooltipNumbers\">100~~0.04~~</c> damage per second ~~0.05~~";
    private readonly string _coloredTextScaling2Corrected = "<c val=\"#TooltipNumbers\">100 (+4% per level)</c> damage per second  (+5% per level)";
    private readonly string _coloredTextScaling3 = "<c val=\"#TooltipNumbers\">100~~no-scale~~</c> damage per second~~0.05~~";
    private readonly string _coloredTextScaling3Corrected = "<c val=\"#TooltipNumbers\">100~~no-scale~~</c> damage per second (+5% per level)";
    private readonly string _coloredTextScaling4 = "<c val=\"#TooltipNumbers\">100~~0.04</c> damage per second~~0.05~~";
    private readonly string _coloredTextScaling4Corrected = "<c val=\"#TooltipNumbers\">100~~0.04</c> damage per second (+5% per level)";
    private readonly string _coloredTextScaling5 = "<c val=\"#TooltipNumbers\">100~~no-scale~~##ERROR</c> damage per second~~0.05~~";
    private readonly string _coloredTextScaling5Corrected = "<c val=\"#TooltipNumbers\">100~~no-scale~~##ERROR</c> damage per second (+5% per level)";
    private readonly string _coloredTextScalingCustomScalingTag = "Deal <c val=\"#TooltipNumbers\">135<c val=\"#ColorGray\">~~0.05~~</c></c> damage to enemies in the area.";
    private readonly string _coloredTextScalingCustomScalingTagCorrected = "Deal <c val=\"#TooltipNumbers\">135</c><c val=\"#ColorGray\"> (+5% per level)</c> damage to enemies in the area.";

    // text with error token
    private readonly string _errorText1 = "<c val=\"#TooltipNumbers\">100##ERROR##~~0.04~~</c> damage per second<n/>";
    private readonly string _errorText1Corrected = "<c val=\"#TooltipNumbers\">100 (+4% per level)</c> damage per second<n/>";
    private readonly string _errorText2 = "<c val=\"FF8000\">Gain <c val=\"#TooltipNumbers\">30##ERROR##%</c> points</c>";
    private readonly string _errorText2Corrected = "Gain 30% points";
    private readonly string _errorText3 = "100##ERROR##<n/> damage per second<n/>";
    private readonly string _errorText3Corrected = "100<n/> damage per second<n/>";

    // no scale tag
    private readonly string _noScaleText1 = "100~~no-scale~~ damage per second";
    private readonly string _noScaleText2 = "100~~0.04 damage per second";
    private readonly string _noScaleText3 = "100 0.04~~ damage per second";
    private readonly string _noScaleText4 = "100~0.04~~ damage per second";
    private readonly string _noScaleText5 = "100~~0.04~ damage per second";

    // no error token
    private readonly string _noErrorText1 = "100##hello##<n/> damage per second<n/>";
    private readonly string _noErrorText2 = "100 ERROR##<n/> damage per second<n/>";
    private readonly string _noErrorText3 = "100##ERROR<n/> damage per second<n/>";
    private readonly string _noErrorText4 = "100#ERROR##<n/> damage per second<n/>";
    private readonly string _noErrorText5 = "100##ERROR#<n/> damage per second<n/>";

    // other languages
    private readonly string _meiSnowBlindEsES = "Lanzas una bola de nieve que golpea a todos los enemigos en un área. Los enemigos golpeados reciben <c val=\"bfd4fd\">70~~0.045~~</c> de daño, quedan ralentizados un <c val=\"bfd4fd\">35%</c> y cegados durante <c val=\"bfd4fd\">1,75</c> s.";
    private readonly string _meiSnowBlindEsMX = "Lanza una bola de nieve que golpea a todos los enemigos en un área. Los enemigos golpeados reciben <c val=\"bfd4fd\">70~~0.045~~</c> de daño, son ralentizados un <c val=\"bfd4fd\">35%</c> y quedan cegados durante <c val=\"bfd4fd\">1.75</c> segundos.";
    private readonly string _meiSnowBlindFrFR = "Lance une boule de neige qui frappe tous les ennemis dans une zone. Les ennemis touchés subissent <c val=\"bfd4fd\">70~~0.045~~</c> points de dégâts, sont ralentis de <c val=\"bfd4fd\">35%</c> et sont aveuglés pendant <c val=\"bfd4fd\">1,75</c> seconde.";
    private readonly string _meiSnowBlindItIT = "Lancia una palla di neve che colpisce tutti i nemici in un'area. I nemici colpiti subiscono <c val=\"bfd4fd\">70~~0.045~~</c> danni, sono rallentati del <c val=\"bfd4fd\">35%</c> e sono accecati per <c val=\"bfd4fd\">1,75</c> s.";
    private readonly string _meiSnowBlindKoKR = "눈덩이를 던져 대상 지역의 모든 적에게 <c val=\"bfd4fd\">70~~0.045~~</c>의 피해를 주고, <c val=\"bfd4fd\">1.75</c>초 동안 <c val=\"bfd4fd\">35%</c> 느려지고 실명하게 합니다.";
    private readonly string _meiSnowBlindPlPL = "Mei ciska śnieżką, która trafia wszystkich przeciwników na danym obszarze. Trafieni przeciwnicy otrzymują <c val=\"bfd4fd\">70~~0.045~~</c> pkt. obrażeń, zostają spowolnieni o <c val=\"bfd4fd\">35%</c>, a także oślepieni na <c val=\"bfd4fd\">1,75</c> sek.";
    private readonly string _meiSnowBlindPtBR = "Joga uma bola de neve que atinge todos os inimigos na área. Inimigos atingidos recebem <c val=\"bfd4fd\">70~~0.045~~</c> de dano, são desacelerados em <c val=\"bfd4fd\">35%</c> e ficam cegos por <c val=\"bfd4fd\">1,75</c> s.";
    private readonly string _meiSnowBlindRuRU = "Бросает снежок, поражая противников в области действия. Пораженные цели получают <c val=\"bfd4fd\">70~~0.045~~</c> ед. урона, замедляются на <c val=\"bfd4fd\">35%</c> и ослепляются на <c val=\"bfd4fd\">1,75</c> сек.";
    private readonly string _meiSnowBlindZhCN = "投掷一个雪球，击中区域内所有敌人。被击中的敌人受到<c val=\"bfd4fd\">70~~0.045~~</c>点伤害，同时会被减速<c val=\"bfd4fd\">35%</c>并且被致盲，持续<c val=\"bfd4fd\">1.75</c>秒。";
    private readonly string _meiSnowBlindZhTW = "投擲一顆雪球，命中範圍內的所有敵人。命中的敵人受到<c val=\"bfd4fd\">70~~0.045~~</c>點傷害和緩速<c val=\"bfd4fd\">35%</c>，同時會目盲<c val=\"bfd4fd\">1.75</c>秒。";

    private readonly string _meiSnowBlindEsESColorWithScaling = "Lanzas una bola de nieve que golpea a todos los enemigos en un área. Los enemigos golpeados reciben <c val=\"bfd4fd\">70 (+4,5% por nivel)</c> de daño, quedan ralentizados un <c val=\"bfd4fd\">35%</c> y cegados durante <c val=\"bfd4fd\">1,75</c> s.";
    private readonly string _meiSnowBlindEsMXColorWithScaling = "Lanza una bola de nieve que golpea a todos los enemigos en un área. Los enemigos golpeados reciben <c val=\"bfd4fd\">70 (+4.5% por nivel)</c> de daño, son ralentizados un <c val=\"bfd4fd\">35%</c> y quedan cegados durante <c val=\"bfd4fd\">1.75</c> segundos.";
    private readonly string _meiSnowBlindFrFRColorWithScaling = "Lance une boule de neige qui frappe tous les ennemis dans une zone. Les ennemis touchés subissent <c val=\"bfd4fd\">70 (+4,5 % par niveau)</c> points de dégâts, sont ralentis de <c val=\"bfd4fd\">35%</c> et sont aveuglés pendant <c val=\"bfd4fd\">1,75</c> seconde.";
    private readonly string _meiSnowBlindItITColorWithScaling = "Lancia una palla di neve che colpisce tutti i nemici in un'area. I nemici colpiti subiscono <c val=\"bfd4fd\">70 (+4,5% per livello)</c> danni, sono rallentati del <c val=\"bfd4fd\">35%</c> e sono accecati per <c val=\"bfd4fd\">1,75</c> s.";
    private readonly string _meiSnowBlindKoKRColorWithScaling = "눈덩이를 던져 대상 지역의 모든 적에게 <c val=\"bfd4fd\">70 (레벨당 +4.5%)</c>의 피해를 주고, <c val=\"bfd4fd\">1.75</c>초 동안 <c val=\"bfd4fd\">35%</c> 느려지고 실명하게 합니다.";
    private readonly string _meiSnowBlindPlPLColorWithScaling = "Mei ciska śnieżką, która trafia wszystkich przeciwników na danym obszarze. Trafieni przeciwnicy otrzymują <c val=\"bfd4fd\">70 (+4,5% na poziom)</c> pkt. obrażeń, zostają spowolnieni o <c val=\"bfd4fd\">35%</c>, a także oślepieni na <c val=\"bfd4fd\">1,75</c> sek.";
    private readonly string _meiSnowBlindPtBRColorWithScaling = "Joga uma bola de neve que atinge todos os inimigos na área. Inimigos atingidos recebem <c val=\"bfd4fd\">70 (+4,5% por nível)</c> de dano, são desacelerados em <c val=\"bfd4fd\">35%</c> e ficam cegos por <c val=\"bfd4fd\">1,75</c> s.";
    private readonly string _meiSnowBlindRuRUColorWithScaling = "Бросает снежок, поражая противников в области действия. Пораженные цели получают <c val=\"bfd4fd\">70 (+4,5% за уровень)</c> ед. урона, замедляются на <c val=\"bfd4fd\">35%</c> и ослепляются на <c val=\"bfd4fd\">1,75</c> сек.";
    private readonly string _meiSnowBlindZhCNColorWithScaling = "投掷一个雪球，击中区域内所有敌人。被击中的敌人受到<c val=\"bfd4fd\">70（每级+4.5%）</c>点伤害，同时会被减速<c val=\"bfd4fd\">35%</c>并且被致盲，持续<c val=\"bfd4fd\">1.75</c>秒。";
    private readonly string _meiSnowBlindZhTWColorWithScaling = "投擲一顆雪球，命中範圍內的所有敵人。命中的敵人受到<c val=\"bfd4fd\">70（每級+4.5%）</c>點傷害和緩速<c val=\"bfd4fd\">35%</c>，同時會目盲<c val=\"bfd4fd\">1.75</c>秒。";

    [TestMethod]
    public void ValidateTest()
    {
        Assert.AreEqual(_noTagsDescription, GameStringParser.GetInstance(_noTagsDescription).GetRawText()); // no changes
        Assert.AreEqual(_normalTagsDescription1, GameStringParser.GetInstance(_normalTagsDescription1).GetRawText()); // no changes
        Assert.AreEqual(_normalTagsDescription2, GameStringParser.GetInstance(_normalTagsDescription2).GetRawText()); // no changes
        Assert.AreEqual(_noTagsDescription, GameStringParser.GetInstance(_extraTagDescription1).GetRawText());
        Assert.AreEqual(_noTagsDescription, GameStringParser.GetInstance(_extraTagDescription2).GetRawText());
        Assert.AreEqual(_noTagsDescription, GameStringParser.GetInstance(_extraTagDescription3).GetRawText());
        Assert.AreEqual(_noTagsDescription, GameStringParser.GetInstance(_extraTagDescription4).GetRawText());
        Assert.AreEqual(_newLineTagDescription1, GameStringParser.GetInstance(_newLineTagDescription1).GetRawText()); // no changes
        Assert.AreEqual(_newLineTagDescription2, GameStringParser.GetInstance(_newLineTagDescription2).GetRawText()); // no changes
        Assert.AreEqual(_selfCloseTagDescription1, GameStringParser.GetInstance(_selfCloseTagDescription1).GetRawText()); // no changes
        Assert.AreEqual(_selfCloseTagDescription2, GameStringParser.GetInstance(_selfCloseTagDescription2).GetRawText()); // no changes
        Assert.AreEqual(_selfCloseTagDescription3, GameStringParser.GetInstance(_selfCloseTagDescription3).GetRawText()); // no changes
        Assert.AreEqual(_selfCloseTagDescription4, GameStringParser.GetInstance(_selfCloseTagDescription4).GetRawText()); // no changes
        Assert.AreEqual(_normalTagsDescription2, GameStringParser.GetInstance(_duplicateTagsDescription1).GetRawText());
        Assert.AreEqual(_normalTagsDescription2, GameStringParser.GetInstance(_duplicateTagsDescription2).GetRawText());
        Assert.AreEqual(_spaceTagDescription1, GameStringParser.GetInstance(_spaceTagDescription1).GetRawText()); // no changes
        Assert.AreEqual(_spaceTagDescription2, GameStringParser.GetInstance(_spaceTagDescription2).GetRawText()); // no changes
        Assert.AreEqual(_scaleTokenDescription1, GameStringParser.GetInstance(_scaleTokenDescription1).GetRawText()); // no changes
        Assert.AreEqual(_specialCase1, GameStringParser.GetInstance(_specialCase1).GetRawText()); // no changes
        Assert.AreEqual(_specialCase2, GameStringParser.GetInstance(_specialCase2).GetRawText()); // no changes
        Assert.AreEqual(_specialCase1, GameStringParser.GetInstance(_specialCase2).GetPlainText(false, false));
        Assert.AreEqual(_doubleLessThanCharacterCorrected, GameStringParser.GetInstance(_doubleLessThanCharacter).GetRawText());
        Assert.AreEqual(_doubleLessThanCharacterWithSpaceCorrected, GameStringParser.GetInstance(_doubleLessThanCharacterWithSpace).GetRawText());
    }

    [TestMethod]
    public void ValidateBrokenTagsTest()
    {
        Assert.AreEqual(_incompleteTagDescription1Corrected, GameStringParser.GetInstance(_incompleteTagDescription1).GetRawText());
        Assert.AreEqual(_incompleteTagDescription2Corrected, GameStringParser.GetInstance(_incompleteTagDescription2).GetRawText());
        Assert.AreEqual(_incompleteTagDescription3Corrected, GameStringParser.GetInstance(_incompleteTagDescription3).GetRawText());
        Assert.AreEqual(_incompleteTagDescription4Corrected, GameStringParser.GetInstance(_incompleteTagDescription4).GetRawText());
        Assert.AreEqual(_incompleteTagDescription5Corrected, GameStringParser.GetInstance(_incompleteTagDescription5).GetRawText());
    }

    [TestMethod]
    public void ValidateConvertedNewlineTagsTest()
    {
        Assert.AreEqual(_convertNewLineTagDescription1Corrected, GameStringParser.GetInstance(_convertNewLineTagDescription1).GetRawText());
        Assert.AreEqual(_convertNewLineTagDescription2Corrected, GameStringParser.GetInstance(_convertNewLineTagDescription2).GetRawText());
        Assert.AreEqual(_convertNewLineTagDescription3Corrected, GameStringParser.GetInstance(_convertNewLineTagDescription3).GetRawText());
        Assert.AreEqual(_convertNewLineTagDescription4Corrected, GameStringParser.GetInstance(_convertNewLineTagDescription4).GetRawText());
    }

    [TestMethod]
    public void ValidateCaseTagsTest()
    {
        Assert.AreEqual(_upperCaseTagDescription1Corrected, GameStringParser.GetInstance(_upperCaseTagDescription1).GetRawText());
    }

    [TestMethod]
    public void ValidateExtraSpaceInTagsTest()
    {
        Assert.AreEqual(_normalTagsDescription2, GameStringParser.GetInstance(_extraSpacesTagDescription1).GetRawText());
        Assert.AreEqual(_normalTagsDescription2, GameStringParser.GetInstance(_extraSpacesTagDescription2).GetRawText());
    }

    [TestMethod]
    public void ValidateEmptyTagsTest()
    {
        Assert.AreEqual(_emptyTagsDescription1Corrected, GameStringParser.GetInstance(_emptyTagsDescription1).GetRawText());
        Assert.AreEqual(_emptyTagsDescription2Corrected, GameStringParser.GetInstance(_emptyTagsDescription2).GetRawText());
        Assert.AreEqual(_emptyTagsDescription3Corrected, GameStringParser.GetInstance(_emptyTagsDescription3).GetRawText());
    }

    [TestMethod]
    public void ValidateNestedTagsTest()
    {
        Assert.AreEqual(_nestedTagDescription1Corrected, GameStringParser.GetInstance(_nestedTagDescription1).GetRawText());
        Assert.AreEqual(_nestedTagDescription2Corrected, GameStringParser.GetInstance(_nestedTagDescription2).GetRawText());
        Assert.AreEqual(_nestedTagDescription3Corrected, GameStringParser.GetInstance(_nestedTagDescription3).GetRawText());
        Assert.AreEqual(_nestedTagDescription4Corrected, GameStringParser.GetInstance(_nestedTagDescription4).GetRawText());
        Assert.AreEqual(_nestedTagDescription5Corrected, GameStringParser.GetInstance(_nestedTagDescription5).GetRawText());
    }

    [TestMethod]
    public void ValidateNestedNewLineTagsTest()
    {
        Assert.AreEqual(_nestedNewLineTagDescription1Corrected, GameStringParser.GetInstance(_nestedNewLineTagDescription1).GetRawText());
        Assert.AreEqual(_nestedNewLineTagDescription2Corrected, GameStringParser.GetInstance(_nestedNewLineTagDescription2).GetRawText());
    }

    [TestMethod]
    public void ValidateRealDescriptionTest()
    {
        Assert.AreEqual(_diabloBlackSoulstoneCorrected, GameStringParser.GetInstance(_diabloBlackSoulstone).GetRawText());
        Assert.AreEqual(_dvaMechSelfDestructCorrected, GameStringParser.GetInstance(_dvaMechSelfDestruct).GetRawText());
        Assert.AreEqual(_valeeraCheapShotCorrected, GameStringParser.GetInstance(_valeeraCheapShot).GetRawText());
        Assert.AreEqual(_crusaderPunishSame, GameStringParser.GetInstance(_crusaderPunish).GetRawText());
        Assert.AreEqual(_meiSnowBlindDeDECorrected, GameStringParser.GetInstance(_meiSnowBlindDeDE, StormLocale.DEDE).GetRawText());
    }

    [TestMethod]
    public void ValidatePlainTextTest()
    {
        Assert.AreEqual(_plainText1, GameStringParser.GetInstance(_nestedTagDescription1).GetPlainText(false, false));
        Assert.AreEqual(_plainText2, GameStringParser.GetInstance(_nestedNewLineTagDescription2Corrected).GetPlainText(false, false));
        Assert.AreEqual(_plainText3, GameStringParser.GetInstance(_valeeraCheapShotCorrected).GetPlainText(false, false));
        Assert.AreEqual(_plainText4Corrected, GameStringParser.GetInstance(_plainText4).GetPlainText(false, false));
        Assert.AreEqual(_plainText5Corrected, GameStringParser.GetInstance(_plainText5).GetPlainText(false, false));
        Assert.AreEqual(_plainText6Corrected, GameStringParser.GetInstance(_plainText6).GetPlainText(false, false));
        Assert.AreEqual(_plainTextMeiSnowBlindDeDECorrected, GameStringParser.GetInstance(_meiSnowBlindDeDE, StormLocale.DEDE).GetPlainText(false, false));
        Assert.AreEqual(_plainTextWithImgCorrected, GameStringParser.GetInstance(_plainTextWithImg).GetPlainText(false, false));
        Assert.AreEqual(_plainTextCustomScalingTagCorrected, GameStringParser.GetInstance(_plainTextCustomScalingTag).GetPlainText(false, false));
    }

    [TestMethod]
    public void ValidatePlainTextNewlineTest()
    {
        Assert.AreEqual(_plainTextNewline1, GameStringParser.GetInstance(_nestedNewLineTagDescription1Corrected).GetPlainText(true, false));
        Assert.AreEqual(_plainTextNewline2, GameStringParser.GetInstance(_valeeraCheapShotCorrected).GetPlainText(true, false));
        Assert.AreEqual(_plainTextNewline3Corrected, GameStringParser.GetInstance(_plainTextNewline3).GetPlainText(true, false));
    }

    [TestMethod]
    public void ValidatePlainTextScalingTest()
    {
        Assert.AreEqual(_plainTextScaling1Corrected, GameStringParser.GetInstance(_plainTextScaling1).GetPlainText(false, true));
        Assert.AreEqual(_plainTextScaling2Corrected, GameStringParser.GetInstance(_plainTextScaling2).GetPlainText(false, true));
        Assert.AreEqual(_plainTextScalingMeiSnowBlindDeDECorrected, GameStringParser.GetInstance(_meiSnowBlindDeDE, StormLocale.DEDE).GetPlainText(false, true));
        Assert.AreEqual(_plainTextScalingCustomScalingTagCorrected, GameStringParser.GetInstance(_plainTextScalingCustomScalingTag).GetPlainText(false, true));
    }

    [TestMethod]
    public void ValidatePlainTextScalingNewlineTest()
    {
        Assert.AreEqual(_plainTextScalingNewline1Corrected, GameStringParser.GetInstance(_plainTextScalingNewline1).GetPlainText(true, true));
        Assert.AreEqual(_plainTextScalingNewline2Corrected, GameStringParser.GetInstance(_plainTextScalingNewline2).GetPlainText(true, true));
    }

    [TestMethod]
    public void ValidateColoredTextTest()
    {
        Assert.AreEqual(_coloredText1Corrected, GameStringParser.GetInstance(_coloredText1).GetColoredText(false));
        Assert.AreEqual(_coloredText2Corrected, GameStringParser.GetInstance(_coloredText2).GetColoredText(false));
        Assert.AreEqual(_coloredTextWithImgCorrected, GameStringParser.GetInstance(_coloredTextWithImg).GetColoredText(false));
        Assert.AreEqual(_coloredTextCustomScalingTagCorrected, GameStringParser.GetInstance(_coloredTextCustomScalingTag).GetColoredText(false));
    }

    [TestMethod]
    public void ValidateColoredTextScalingTest()
    {
        Assert.AreEqual(_coloredTextScaling1Corrected, GameStringParser.GetInstance(_coloredTextScaling1).GetColoredText(true));
        Assert.AreEqual(_coloredTextScaling2Corrected, GameStringParser.GetInstance(_coloredTextScaling2).GetColoredText(true));
        Assert.AreEqual(_coloredTextScaling3Corrected, GameStringParser.GetInstance(_coloredTextScaling3).GetColoredText(true));
        Assert.AreEqual(_coloredTextScaling4Corrected, GameStringParser.GetInstance(_coloredTextScaling4).GetColoredText(true));
        Assert.AreEqual(_coloredTextScaling5Corrected, GameStringParser.GetInstance(_coloredTextScaling5).GetColoredText(true));
        Assert.AreEqual(_coloredTextScalingCustomScalingTagCorrected, GameStringParser.GetInstance(_coloredTextScalingCustomScalingTag).GetColoredText(true));
    }

    [TestMethod]
    public void ValidateErrorTextTest()
    {
        Assert.AreEqual(_errorText1, GameStringParser.GetInstance(_errorText1).GetRawText());
        Assert.AreEqual(_errorText1Corrected, GameStringParser.GetInstance(_errorText1).GetColoredText(true));
        Assert.AreEqual(_errorText2Corrected, GameStringParser.GetInstance(_errorText2).GetPlainText(false, false));
        Assert.AreEqual(_errorText3Corrected, GameStringParser.GetInstance(_errorText3).GetPlainText(true, false));
    }

    [TestMethod]
    public void ValidateSpaceTagsTest()
    {
        Assert.AreEqual(_spaceTagNormalDescription1, GameStringParser.GetInstance(_spaceTagDescription1).GetColoredText(true));
        Assert.AreEqual(_spaceTagNormalDescription2, GameStringParser.GetInstance(_spaceTagDescription2).GetColoredText(true));
        Assert.AreEqual(_spaceTagNormalDescription3, GameStringParser.GetInstance(_spaceTagDescription3).GetColoredText(true));
        Assert.AreEqual(_spaceTagNormalDescription4, GameStringParser.GetInstance(_spaceTagDescription4).GetColoredText(true));
        Assert.AreEqual(_spaceTagNormalDescription5, GameStringParser.GetInstance(_spaceTagDescription5).GetColoredText(true));
        Assert.AreEqual(_spaceTagNormalDescription1, GameStringParser.GetInstance(_spaceTagDescription1).GetPlainText(false, true));
        Assert.AreEqual(_spaceTagNormalDescription2, GameStringParser.GetInstance(_spaceTagDescription2).GetPlainText(true, true));
        Assert.AreEqual(_spaceTagNormalDescription3, GameStringParser.GetInstance(_spaceTagDescription3).GetPlainText(true, true));
        Assert.AreEqual(_spaceTagNormalDescription4, GameStringParser.GetInstance(_spaceTagDescription4).GetPlainText(true, true));
        Assert.AreEqual(_spaceTagNormalDescription5, GameStringParser.GetInstance(_spaceTagDescription5).GetPlainText(true, true));
    }

    [TestMethod]
    public void LanguageTest()
    {
        Assert.AreEqual(_meiSnowBlindEsESColorWithScaling, GameStringParser.GetInstance(_meiSnowBlindEsES, StormLocale.ESES).GetColoredText(true));
        Assert.AreEqual(_meiSnowBlindEsMXColorWithScaling, GameStringParser.GetInstance(_meiSnowBlindEsMX, StormLocale.ESMX).GetColoredText(true));
        Assert.AreEqual(_meiSnowBlindFrFRColorWithScaling, GameStringParser.GetInstance(_meiSnowBlindFrFR, StormLocale.FRFR).GetColoredText(true));
        Assert.AreEqual(_meiSnowBlindItITColorWithScaling, GameStringParser.GetInstance(_meiSnowBlindItIT, StormLocale.ITIT).GetColoredText(true));
        Assert.AreEqual(_meiSnowBlindKoKRColorWithScaling, GameStringParser.GetInstance(_meiSnowBlindKoKR, StormLocale.KOKR).GetColoredText(true));
        Assert.AreEqual(_meiSnowBlindPlPLColorWithScaling, GameStringParser.GetInstance(_meiSnowBlindPlPL, StormLocale.PLPL).GetColoredText(true));
        Assert.AreEqual(_meiSnowBlindPtBRColorWithScaling, GameStringParser.GetInstance(_meiSnowBlindPtBR, StormLocale.PTBR).GetColoredText(true));
        Assert.AreEqual(_meiSnowBlindRuRUColorWithScaling, GameStringParser.GetInstance(_meiSnowBlindRuRU, StormLocale.RURU).GetColoredText(true));
        Assert.AreEqual(_meiSnowBlindZhCNColorWithScaling, GameStringParser.GetInstance(_meiSnowBlindZhCN, StormLocale.ZHCN).GetColoredText(true));
        Assert.AreEqual(_meiSnowBlindZhTWColorWithScaling, GameStringParser.GetInstance(_meiSnowBlindZhTW, StormLocale.ZHTW).GetColoredText(true));
    }

    [TestMethod]
    public void LanguageTest_ScalingValueHasLocaleDecimalComma_ReturnsLocalizedScalingText()
    {
        // same gamestrings as LanguageTest, but the scaling token uses the locale's comma like the rest of the numbers
        Assert.AreEqual(_plainTextScalingMeiSnowBlindDeDECorrected, GameStringParser.GetInstance(_meiSnowBlindDeDE.Replace("~~0.045~~", "~~0,045~~", StringComparison.Ordinal), StormLocale.DEDE).GetPlainText(false, true));
        Assert.AreEqual(_meiSnowBlindEsESColorWithScaling, GameStringParser.GetInstance(_meiSnowBlindEsES.Replace("~~0.045~~", "~~0,045~~", StringComparison.Ordinal), StormLocale.ESES).GetColoredText(true));
        Assert.AreEqual(_meiSnowBlindFrFRColorWithScaling, GameStringParser.GetInstance(_meiSnowBlindFrFR.Replace("~~0.045~~", "~~0,045~~", StringComparison.Ordinal), StormLocale.FRFR).GetColoredText(true));
        Assert.AreEqual(_meiSnowBlindItITColorWithScaling, GameStringParser.GetInstance(_meiSnowBlindItIT.Replace("~~0.045~~", "~~0,045~~", StringComparison.Ordinal), StormLocale.ITIT).GetColoredText(true));
        Assert.AreEqual(_meiSnowBlindPlPLColorWithScaling, GameStringParser.GetInstance(_meiSnowBlindPlPL.Replace("~~0.045~~", "~~0,045~~", StringComparison.Ordinal), StormLocale.PLPL).GetColoredText(true));
        Assert.AreEqual(_meiSnowBlindPtBRColorWithScaling, GameStringParser.GetInstance(_meiSnowBlindPtBR.Replace("~~0.045~~", "~~0,045~~", StringComparison.Ordinal), StormLocale.PTBR).GetColoredText(true));
        Assert.AreEqual(_meiSnowBlindRuRUColorWithScaling, GameStringParser.GetInstance(_meiSnowBlindRuRU.Replace("~~0.045~~", "~~0,045~~", StringComparison.Ordinal), StormLocale.RURU).GetColoredText(true));
    }

    [TestMethod]
    [DataRow(StormLocale.DEDE, "deals 70 (+4,5 % pro Stufe) damage")]
    [DataRow(StormLocale.FRFR, "deals 70 (+4,5 % par niveau) damage")]
    [DataRow(StormLocale.RURU, "deals 70 (+4,5% за уровень) damage")]
    public void GetPlainText_ScalingValueHasLocaleDecimalComma_ParsesAsScalingToken(StormLocale stormLocale, string correctPlainTextWithScaling)
    {
        // arrange
        string text = "deals <c val=\"#TooltipNumbers\">70~~0,045~~</c> damage";
        GameStringParser descriptionParser = GameStringParser.GetInstance(text, stormLocale);

        // act
        string resultRaw = descriptionParser.GetRawText();
        string resultPlainText = descriptionParser.GetPlainText(false, false);
        string resultPlainTextWithScaling = descriptionParser.GetPlainText(false, true);

        // assert
        Assert.AreEqual(text, resultRaw);
        Assert.AreEqual("deals 70 damage", resultPlainText);
        Assert.AreEqual(correctPlainTextWithScaling, resultPlainTextWithScaling);
    }

    [TestMethod]
    [DataRow(StormLocale.ENUS)]
    [DataRow(StormLocale.ESMX)]
    [DataRow(StormLocale.KOKR)]
    [DataRow(StormLocale.ZHCN)]
    [DataRow(StormLocale.ZHTW)]
    public void GetPlainText_ScalingValueHasCommaForPeriodLocale_IsNotAScalingToken(StormLocale stormLocale)
    {
        // arrange
        string text = "deals 70~~0,045~~ damage";
        GameStringParser descriptionParser = GameStringParser.GetInstance(text, stormLocale);

        // act
        string resultPlainText = descriptionParser.GetPlainText(false, false);
        string resultPlainTextWithScaling = descriptionParser.GetPlainText(false, true);

        // assert
        Assert.AreEqual(text, resultPlainText);
        Assert.AreEqual(text, resultPlainTextWithScaling);
    }

    [TestMethod]
    [DataRow("deals 70~~0,04,5~~ damage")]
    [DataRow("deals 70~~0.04,5~~ damage")]
    [DataRow("deals 70~~0,04.5~~ damage")]
    [DataRow("deals 70~~0.04.5~~ damage")]
    public void GetPlainText_ScalingValueHasTwoDecimalSeparators_IsNotAScalingToken(string text)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance(text, StormLocale.DEDE);

        // act
        string result = descriptionParser.GetPlainText(false, true);

        // assert
        Assert.AreEqual(text, result);
    }

    [TestMethod]
    public void GetDecimalSeparator_EachStormLocale_MatchesCultureInfoDecimalSeparator()
    {
        foreach (StormLocale stormLocale in Enum.GetValues<StormLocale>())
        {
            // arrange
            string cultureDecimalSeparator = StormLocaleCulture.GetCultureInfo(stormLocale).NumberFormat.NumberDecimalSeparator;

            // act
            char result = GameStringParser.GetDecimalSeparator(stormLocale);

            // assert
            Assert.AreEqual(cultureDecimalSeparator, result.ToString(), stormLocale.ToString());
        }
    }

    [TestMethod]
    public void NoScaleTokenTest()
    {
        Assert.AreEqual(_noScaleText1, GameStringParser.GetInstance(_noScaleText1).GetColoredText(true));
        Assert.AreEqual(_noScaleText2, GameStringParser.GetInstance(_noScaleText2).GetColoredText(true));
        Assert.AreEqual(_noScaleText3, GameStringParser.GetInstance(_noScaleText3).GetColoredText(true));
        Assert.AreEqual(_noScaleText4, GameStringParser.GetInstance(_noScaleText4).GetColoredText(true));
        Assert.AreEqual(_noScaleText5, GameStringParser.GetInstance(_noScaleText5).GetColoredText(true));

        Assert.AreEqual(_noScaleText1, GameStringParser.GetInstance(_noScaleText1).GetPlainText(false, true));
        Assert.AreEqual(_noScaleText2, GameStringParser.GetInstance(_noScaleText2).GetPlainText(false, true));
        Assert.AreEqual(_noScaleText3, GameStringParser.GetInstance(_noScaleText3).GetPlainText(false, true));
        Assert.AreEqual(_noScaleText4, GameStringParser.GetInstance(_noScaleText4).GetPlainText(false, true));
        Assert.AreEqual(_noScaleText5, GameStringParser.GetInstance(_noScaleText5).GetPlainText(false, true));
    }

    [TestMethod]
    public void NoErrorTokensTest()
    {
        Assert.AreEqual(_noErrorText1, GameStringParser.GetInstance(_noErrorText1).GetRawText());
        Assert.AreEqual(_noErrorText2, GameStringParser.GetInstance(_noErrorText2).GetRawText());
        Assert.AreEqual(_noErrorText3, GameStringParser.GetInstance(_noErrorText3).GetRawText());
        Assert.AreEqual(_noErrorText4, GameStringParser.GetInstance(_noErrorText4).GetRawText());
        Assert.AreEqual(_noErrorText5, GameStringParser.GetInstance(_noErrorText5).GetRawText());

        Assert.AreEqual(_noErrorText1, GameStringParser.GetInstance(_noErrorText1).GetPlainText(true, false));
        Assert.AreEqual(_noErrorText2, GameStringParser.GetInstance(_noErrorText2).GetPlainText(true, false));
        Assert.AreEqual(_noErrorText3, GameStringParser.GetInstance(_noErrorText3).GetPlainText(true, false));
        Assert.AreEqual(_noErrorText4, GameStringParser.GetInstance(_noErrorText4).GetPlainText(true, false));
        Assert.AreEqual(_noErrorText5, GameStringParser.GetInstance(_noErrorText5).GetPlainText(true, false));
    }

    [TestMethod]
    public void StyleTagVariables_MultipleOfSameStyleVars_ReturnsOne()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("<s val=\"StandardTooltipHeader\">Archon </s><n/><s val=\"StandardTooltipHeader\">Cooldown: <s/>", extractFontVars: true);

        // act
        descriptionParser.GetRawText();
        List<string> styleTagVars = [.. descriptionParser.StyleTagVariables!];

        // assert
        Assert.AreSequenceEqual(
            new List<string>()
            {
                "StandardTooltipHeader",
            },
            styleTagVars,
            SequenceOrder.InAnyOrder);
    }

    [TestMethod]
    public void StyleConstantTagVariables_MultipleOfSameStyleVars_ReturnsOne()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance(_normalTagsDescription1, extractFontVars: true);

        // act
        descriptionParser.GetRawText();
        List<string> styleConstantTagVars = [.. descriptionParser.StyleConstantTagVariables!];

        // assert
        Assert.AreSequenceEqual(
            new List<string>()
            {
                "#TooltipNumbers",
            },
            styleConstantTagVars,
            SequenceOrder.InAnyOrder);
    }

    [TestMethod]
    public void StyleTagVariables_DifferentStyleVars_ReturnsAll()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("<s val=\"StandardTooltipHeader\">Archon </s><n/><s val=\"StandardTooltipDetails\">Cooldown: </s>", extractFontVars: true);

        // act
        descriptionParser.GetRawText();
        List<string> styleTagVars = [.. descriptionParser.StyleTagVariables!];

        // assert
        Assert.AreSequenceEqual(
            new List<string>()
            {
                "StandardTooltipHeader",
                "StandardTooltipDetails",
            },
            styleTagVars,
            SequenceOrder.InAnyOrder);
    }

    [TestMethod]
    public void StyleTagConstantVariables_DifferentStyleVars_ReturnsAll()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("Every <c val=\"#TooltipNumbers1\">18</c> seconds, deals <c val=\"#TooltipNumbers2\">125</c> bonus by <c val=\"#TooltipNumbers3\">2</c> seconds.", extractFontVars: true);

        // act
        descriptionParser.GetRawText();
        List<string> styleConstantTagVars = [.. descriptionParser.StyleConstantTagVariables!];

        // assert
        Assert.AreSequenceEqual(
            new List<string>()
            {
                "#TooltipNumbers1",
                "#TooltipNumbers2",
                "#TooltipNumbers3",
            },
            styleConstantTagVars,
            SequenceOrder.InAnyOrder);
    }

    [TestMethod]
    public void StyleTagVariables_CaseSensitive_Returns2()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("<s val=\"StandardTooltipHeader\">Archon </s><n/><s val=\"standardtooltipheader\">Cooldown: </s>", extractFontVars: true);

        // act
        descriptionParser.GetRawText();
        List<string> styleTagVars = [.. descriptionParser.StyleTagVariables!];

        // assert
        Assert.AreSequenceEqual(
            new List<string>()
            {
                "StandardTooltipHeader",
                "standardtooltipheader",
            },
            styleTagVars,
            SequenceOrder.InAnyOrder);
    }

    [TestMethod]
    public void StyleConstantTagVariables_CaseSensitive_Returns2()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("Every <c val=\" #TooltipNumbers \">18</c> seconds, deals <c val=\"#tooltipnumbers\">125</c> bonus by <c val=\"#TooltipNumbers\">2</c> seconds.", extractFontVars: true);

        // act
        descriptionParser.GetRawText();
        List<string> styleConstantTagVars = [.. descriptionParser.StyleConstantTagVariables!];

        // assert
        Assert.AreSequenceEqual(
            new List<string>()
            {
                "#TooltipNumbers",
                "#tooltipnumbers",
            },
            styleConstantTagVars,
            SequenceOrder.InAnyOrder);
    }

    [TestMethod]
    public void StyleTagVariables_ValHasAPoundSign_ReturnsVal()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance($"<s val=\"#other\">Archon </s>", extractFontVars: true);

        // act
        descriptionParser.GetRawText();
        List<string> styleTagVars = [.. descriptionParser.StyleTagVariables!];

        // assert
        Assert.AreSequenceEqual(
            new List<string>()
            {
                "#other",
            },
            styleTagVars,
            SequenceOrder.InAnyOrder);
    }

    [TestMethod]
    public void StyleConstantTagVariables_ValHasNoPoundSign_ReturnsVal()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance($"Every <c val=\"other\">18</c> seconds", extractFontVars: true);

        // act
        descriptionParser.GetRawText();
        List<string> styleTagVars = [.. descriptionParser.StyleConstantTagVariables!];

        // assert
        Assert.AreSequenceEqual(
            new List<string>()
            {
                "other",
            },
            styleTagVars,
            SequenceOrder.InAnyOrder);
    }

    [TestMethod]
    public void StyleVariables_NoTags_ReturnsEmpty()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("Every 18 seconds.", extractFontVars: true);

        // act
        descriptionParser.GetRawText();
        List<string> styleTagVars = [.. descriptionParser.StyleTagVariables!];
        List<string> styleConstantTagVars = [.. descriptionParser.StyleConstantTagVariables!];

        // assert
        Assert.AreSequenceEqual(
            new List<string>()
            {
            },
            styleTagVars,
            SequenceOrder.InAnyOrder);

        Assert.AreSequenceEqual(
            new List<string>()
            {
            },
            styleConstantTagVars,
            SequenceOrder.InAnyOrder);
    }

    [TestMethod]
    public void StyleTagVariables_ExtractSetToFalse_ReturnsEmpty()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <s val=\"style\">125</s> bonus by <x val=\"#other\">2</x> seconds.", extractFontVars: false);

        // act
        descriptionParser.GetRawText();
        IEnumerable<string>? styleTagVars = descriptionParser.StyleTagVariables;
        IEnumerable<string>? styleConstantTagVars = descriptionParser.StyleConstantTagVariables;

        // assert
        Assert.IsNull(styleTagVars);
        Assert.IsNull(styleConstantTagVars);
    }

    [TestMethod]
    public void StyleTagVariables_StyleTagHasNoValAttribute_ReturnsEmpty()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("Every <c>18</c> seconds", extractFontVars: true);

        // act
        descriptionParser.GetRawText();
        List<string> styleTagVars = [.. descriptionParser.StyleTagVariables!];

        // assert
        Assert.AreSequenceEqual(
            new List<string>()
            {
            },
            styleTagVars,
            SequenceOrder.InAnyOrder);
    }

    [TestMethod]
    public void StyleConstantTagVariables_StyleTagHasNoValAttribute_ReturnsEmpty()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("Every <s>18</s> seconds", extractFontVars: true);

        // act
        descriptionParser.GetRawText();
        List<string> styleConstantTagVars = [.. descriptionParser.StyleConstantTagVariables!];

        // assert
        Assert.AreSequenceEqual(
            new List<string>()
            {
            },
            styleConstantTagVars,
            SequenceOrder.InAnyOrder);
    }

    [TestMethod]
    [DataRow("<c val=\"#TooltipQuest\">Quest: <img path=\"@UI/Icon\"/>Gain</c>", "<c val=\"#TooltipQuest\">Quest: <img path=\"@UI/Icon\"/>Gain</c>", "Quest: Gain")]
    [DataRow("<c val=\"#TooltipQuest\"><img path=\"@UI/Icon\"/>Gain</c>", "<c val=\"#TooltipQuest\"><img path=\"@UI/Icon\"/>Gain</c>", "Gain")] // the image is inside the tag, not before it
    [DataRow("<c val=\"#TooltipQuest\"><img path=\"@UI/Icon\"/></c>", "<c val=\"#TooltipQuest\"><img path=\"@UI/Icon\"/></c>", "")] // not an empty tag
    [DataRow("<c val=\"#TooltipQuest\">Quest:<s val=\"Header\">Gain</s><img path=\"@UI/Icon\"/></c>", "<c val=\"#TooltipQuest\">Quest:</c><s val=\"Header\">Gain</s><c val=\"#TooltipQuest\"><img path=\"@UI/Icon\"/></c>", "Quest:Gain")] // after a nested tag
    [DataRow("<c val=\"#TooltipQuest\">Quest:<img path=\"@UI/Icon\"/>", "<c val=\"#TooltipQuest\">Quest:<img path=\"@UI/Icon\"/></c>", "Quest:")] // missing end tag
    [DataRow("<c val=\"#TooltipQuest\">Quest:</s>Gain</c>", "<c val=\"#TooltipQuest\">Quest:Gain</c>", "Quest:Gain")] // an unmatched end tag is still removed
    public void GetText_SelfCloseTagInsideTag_SelfCloseTagIsKept(string text, string expectedWithTags, string expectedPlainText)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance(text);

        // act
        string rawText = descriptionParser.GetRawText();
        string coloredText = descriptionParser.GetColoredText(true);
        string plainText = descriptionParser.GetPlainText(false, true);

        // assert
        Assert.AreEqual(expectedWithTags, rawText);
        Assert.AreEqual(expectedWithTags, coloredText);
        Assert.AreEqual(expectedPlainText, plainText);
    }

    [TestMethod]
    public void GetColoredText_WithReplacementStyleVars_ReturnsReplacement()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <s val=\"style\">125</s> bonus by <x val=\"#other\">2</x> seconds.", extractFontVars: true);
        descriptionParser.AddStyleVarsWithReplacement("style", "F50707-F64445", false);

        // act
        string result = descriptionParser.GetColoredText(false);

        // assert
        Assert.AreEqual("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <s val=\"F50707-F64445\">125</s> bonus by <x val=\"#other\">2</x> seconds.", result);
    }

    [TestMethod]
    public void GetColoredText_WithReplacementStyleConstantVars_ReturnsReplacement()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <s val=\"style\">125</s> bonus by <x val=\"#other\">2</x> seconds.", extractFontVars: true);
        descriptionParser.AddStyleConstantVarsWithReplacement("#TooltipNumbers", "F50707", false);

        // act
        string result = descriptionParser.GetColoredText(false);

        // assert
        Assert.AreEqual("Every <c val=\"F50707\">18</c> seconds, deals <s val=\"style\">125</s> bonus by <x val=\"#other\">2</x> seconds.", result);
    }

    [TestMethod]
    public void GetColoredText_WithReplacementStyleVarsAndPreserve_ReturnsReplacement()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <s val=\"style\">125</s> bonus by <x val=\"#other\">2</x> seconds.", extractFontVars: true);
        descriptionParser.AddStyleVarsWithReplacement("style", "F50707-F64445", true);

        // act
        string result = descriptionParser.GetColoredText(false);

        // assert
        Assert.AreEqual("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <s val=\"F50707-F64445\" hlt-name=\"style\">125</s> bonus by <x val=\"#other\">2</x> seconds.", result);
    }

    [TestMethod]
    public void GetColoredText_WithReplacementStyleConstantVarsAndPreserve_ReturnsReplacement()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <s val=\"style\">125</s> bonus by <x val=\"#other\">2</x> seconds.", extractFontVars: true);
        descriptionParser.AddStyleConstantVarsWithReplacement("#TooltipNumbers", "F50707", true);

        // act
        string result = descriptionParser.GetColoredText(false);

        // assert
        Assert.AreEqual("Every <c val=\"F50707\" hlt-name=\"#TooltipNumbers\">18</c> seconds, deals <s val=\"style\">125</s> bonus by <x val=\"#other\">2</x> seconds.", result);
    }

    [TestMethod]
    public void GetRawText_WithReplacementStyleVars_ReturnsReplacement()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <s val=\"style\">125</s> bonus by <x val=\"#other\">2</x> seconds.", extractFontVars: true);
        descriptionParser.AddStyleVarsWithReplacement("style", "F50707-F64445", false);

        // act
        string result = descriptionParser.GetRawText();

        // assert
        Assert.AreEqual("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <s val=\"F50707-F64445\">125</s> bonus by <x val=\"#other\">2</x> seconds.", result);
    }

    [TestMethod]
    public void GetRawText_WithReplacementStyleConstantVars_ReturnsReplacement()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("Every <C val=\"#TooltipNumbers\">18</c> seconds, deals <s val=\"style\">125</s> bonus by <x val=\"#other\">2</x> seconds.", extractFontVars: true);
        descriptionParser.AddStyleConstantVarsWithReplacement("#TooltipNumbers", "F50707", false);

        // act
        string result = descriptionParser.GetRawText();

        // assert
        Assert.AreEqual("Every <c val=\"F50707\">18</c> seconds, deals <s val=\"style\">125</s> bonus by <x val=\"#other\">2</x> seconds.", result);
    }

    [TestMethod]
    public void GetRawText_WithReplacementStyleVarsPreserve_ReturnsReplacement()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <s val=\"style\">125</s> bonus by <x val=\"#other\">2</x> seconds.", extractFontVars: true);
        descriptionParser.AddStyleVarsWithReplacement("style", "F50707-F64445", true);

        // act
        string result = descriptionParser.GetRawText();

        // assert
        Assert.AreEqual("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <s val=\"F50707-F64445\" hlt-name=\"style\">125</s> bonus by <x val=\"#other\">2</x> seconds.", result);
    }

    [TestMethod]
    public void GetRawText_WithReplacementStyleConstantVarsPreserve_ReturnsReplacement()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <s val=\"style\">125</s> bonus by <x val=\"#other\">2</x> seconds.", extractFontVars: true);
        descriptionParser.AddStyleConstantVarsWithReplacement("#TooltipNumbers", "F50707", true);

        // act
        string result = descriptionParser.GetRawText();

        // assert
        Assert.AreEqual("Every <c val=\"F50707\" hlt-name=\"#TooltipNumbers\">18</c> seconds, deals <s val=\"style\">125</s> bonus by <x val=\"#other\">2</x> seconds.", result);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void GetPlainText_WithReplacementStyleVars_ReturnsNoReplacement(bool preserve)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <s val=\"style\">125</s> bonus by <x val=\"#other\">2</x> seconds.", extractFontVars: true);
        descriptionParser.AddStyleVarsWithReplacement("style", "F50707-F64445", preserve);

        // act
        string result = descriptionParser.GetPlainText(false, false);

        // assert
        Assert.AreEqual("Every 18 seconds, deals 125 bonus by 2 seconds.", result);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void GetPlainText_WithReplacementStyleConstantVars_ReturnsNoReplacement(bool preserve)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("Every <c val=\"#TooltipNumbers\">18</c> seconds, deals <s val=\"style\">125</s> bonus by <x val=\"#other\">2</x> seconds.", extractFontVars: true);
        descriptionParser.AddStyleConstantVarsWithReplacement("#TooltipNumbers", "F50707", preserve);

        // act
        string result = descriptionParser.GetPlainText(false, false);

        // assert
        Assert.AreEqual("Every 18 seconds, deals 125 bonus by 2 seconds.", result);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void GetColoredText_WithReplacementStyleVarsAndEmptyStyleVar_ReturnsOriginal(bool preserve)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("Every <c val=\"\">18</c> seconds", extractFontVars: true);
        descriptionParser.AddStyleVarsWithReplacement(string.Empty, "00a2ff", preserve);

        // act
        string result = descriptionParser.GetColoredText(false);

        // assert
        Assert.AreEqual("Every <c val=\"\">18</c> seconds", result);
    }

    [TestMethod]
    public void GetColoredText_WithReplacementVarsThatIsSmallerThanOriginal_ReturnsReplacement()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("deals <s val=\"this-is-a-long-style-name\">125</s><c val=\"#this-is-a-long-constant-name\">18</c>", extractFontVars: true);
        descriptionParser.AddStyleVarsWithReplacement("this-is-a-long-style-name", "short", false);
        descriptionParser.AddStyleConstantVarsWithReplacement("#this-is-a-long-constant-name", "short", false);

        // act
        string result = descriptionParser.GetColoredText(false);

        // assert
        Assert.AreEqual("deals <s val=\"short\">125</s><c val=\"short\">18</c>", result);
    }

    [TestMethod]
    public void GetColoredText_WithReplacementVarsThatIsLargerThanOriginal_ReturnsReplacement()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("deals <s val=\"short\">125</s><c val=\"short\">18</c>", extractFontVars: true);
        descriptionParser.AddStyleVarsWithReplacement("short", "this-is-a-long-style-name", false);
        descriptionParser.AddStyleConstantVarsWithReplacement("short", "this-is-a-long-constant-name", false);

        // act
        string result = descriptionParser.GetColoredText(false);

        // assert
        Assert.AreEqual("deals <s val=\"this-is-a-long-style-name\">125</s><c val=\"this-is-a-long-constant-name\">18</c>", result);
    }

    [TestMethod]
    public void GetColoredText_WithReplacementVarsThatIsSmallerThanOriginalPreserve_ReturnsReplacement()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("deals <s val=\"this-is-a-long-style-name\">125</s><c val=\"#this-is-a-long-constant-name\">18</c>", extractFontVars: true);
        descriptionParser.AddStyleVarsWithReplacement("this-is-a-long-style-name", "short", true);
        descriptionParser.AddStyleConstantVarsWithReplacement("#this-is-a-long-constant-name", "short", true);

        // act
        string result = descriptionParser.GetColoredText(false);

        // assert
        Assert.AreEqual("deals <s val=\"short\" hlt-name=\"this-is-a-long-style-name\">125</s><c val=\"short\" hlt-name=\"#this-is-a-long-constant-name\">18</c>", result);
    }

    [TestMethod]
    public void GetColoredText_WithReplacementVarsThatIsLargerThanOriginalPreserve_ReturnsReplacement()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("deals <s val=\"short\">125</s><c val=\"short\">18</c>", extractFontVars: true);
        descriptionParser.AddStyleVarsWithReplacement("short", "this-is-a-long-style-name", true);
        descriptionParser.AddStyleConstantVarsWithReplacement("short", "this-is-a-long-constant-name", true);

        // act
        string result = descriptionParser.GetColoredText(false);

        // assert
        Assert.AreEqual("deals <s val=\"this-is-a-long-style-name\" hlt-name=\"short\">125</s><c val=\"this-is-a-long-constant-name\" hlt-name=\"short\">18</c>", result);
    }

    [TestMethod]
    [DataRow("by <c val=\"#TooltipNumbers\">13700~~0.04~~%</c>", "by <c val=\"#TooltipNumbers\">13700% (+4% per level)</c>")]
    [DataRow("by <c val=\"#TooltipNumbers\">13700%~~0.04~~</c>", "by <c val=\"#TooltipNumbers\">13700% (+4% per level)</c>")]
    [DataRow("by <c val=\"#TooltipNumbers\">13700%<c val=\"#ColorGray\">~~0.04~~</c></c>", "by <c val=\"#TooltipNumbers\">13700%</c><c val=\"#ColorGray\"> (+4% per level)</c>")]
    public void GetColoredText_ValueHasAScalingPercent_ReturnsScalingAfterPercent(string text, string correct)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance(text);

        // act
        string result = descriptionParser.GetColoredText(true);

        // assert
        Assert.AreEqual(correct, result);
    }

    [TestMethod]
    [DataRow("by <c val=\"#TooltipNumbers\">13700~~0.04~~%</c>")]
    [DataRow("by <c val=\"#TooltipNumbers\">13700%~~0.04~~</c>")]
    public void GetColoredText_ValueHasAScalingPercentAndColoredTextWithNoScaling_ReturnsNoScalingText(string text)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance(text);

        // act
        string result = descriptionParser.GetColoredText(false);

        // assert
        Assert.AreEqual("by <c val=\"#TooltipNumbers\">13700%</c>", result);
    }

    [TestMethod]
    public void GetPlainText_HasPercentSign_ReturnsPlainText()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("RefName[%1] did not return a valid actor.");

        // act
        string result = descriptionParser.GetPlainText(false, false);

        // assert
        Assert.AreEqual("RefName[%1] did not return a valid actor.", result);
    }

    [TestMethod]
    [DataRow("<C val=\"#TooltipNumbers\">10", "<c val=\"#TooltipNumbers\">10</c>")]
    [DataRow("<C val=\"FF8000\">Gain <c val=\"#TooltipNumbers\">30%</c> points", "<c val=\"FF8000\">Gain </c><c val=\"#TooltipNumbers\">30%</c><c val=\"FF8000\"> points</c>")]
    public void GetRawText_UpperCaseStartTagWithMissingEndTag_AddsLowerCaseEndTag(string text, string correct)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance(text);

        // act
        string result = descriptionParser.GetRawText();

        // assert
        Assert.AreEqual(correct, result);
    }

    [TestMethod]
    [DataRow("<c val=\"#TooltipNumbers\">10</w> seconds", "<c val=\"#TooltipNumbers\">10 seconds</c>")]
    [DataRow("<c val=\"#TooltipNumbers\">100~~0.04~~", "<c val=\"#TooltipNumbers\">100~~0.04~~</c>")]
    [DataRow("<c val=\"#TooltipNumbers\">100##ERROR##", "<c val=\"#TooltipNumbers\">100##ERROR##</c>")]
    [DataRow("<c val=\"#TooltipNumbers\">Temps<sp/>20", "<c val=\"#TooltipNumbers\">Temps<sp/>20</c>")]
    public void GetRawText_MissingEndTagAfterNonTextItem_AddsEndTag(string text, string correct)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance(text);

        // act
        string result = descriptionParser.GetRawText();

        // assert
        Assert.AreEqual(correct, result);
    }

    [TestMethod]
    [DataRow("Every <c>18</c> seconds", "Every <c>18</c> seconds")]
    [DataRow("previous <w>location.</w> more", "previous <w>location.</w> more")]
    [DataRow("<C>18</c> seconds", "<c>18</c> seconds")]
    [DataRow("<w>a <c>b</c> d</w>", "<w>a </w><c>b</c><w> d</w>")]
    [DataRow("<w>a<n/>b</w> c", "<w>a</w><n/><w>b</w> c")]
    public void GetRawText_StartTagWithNoAttributes_MatchesEndTag(string text, string correct)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance(text);

        // act
        string result = descriptionParser.GetRawText();

        // assert
        Assert.AreEqual(correct, result);
    }

    [TestMethod]
    [DataRow("<c val=\"c\">text</c>", "c", false, "<c val=\"123456\">text</c>")]
    [DataRow("<c val=\"c\">text</c>", "c", true, "<c val=\"123456\" hlt-name=\"c\">text</c>")]
    [DataRow("<c val=\"val\">text</c>", "val", false, "<c val=\"123456\">text</c>")]
    public void GetColoredText_WithReplacementConstantVarThatAppearsEarlierInTag_ReturnsReplacement(string text, string constantVar, bool preserve, string correct)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance(text);
        descriptionParser.AddStyleConstantVarsWithReplacement(constantVar, "123456", preserve);

        // act
        string result = descriptionParser.GetColoredText(false);

        // assert
        Assert.AreEqual(correct, result);
    }

    [TestMethod]
    [DataRow("<s val=\"s\">text</s>", "s", false, "<s val=\"123456\">text</s>")]
    [DataRow("<s val=\"val\">text</s>", "val", true, "<s val=\"123456\" hlt-name=\"val\">text</s>")]
    public void GetColoredText_WithReplacementStyleVarThatAppearsEarlierInTag_ReturnsReplacement(string text, string styleVar, bool preserve, string correct)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance(text);
        descriptionParser.AddStyleVarsWithReplacement(styleVar, "123456", preserve);

        // act
        string result = descriptionParser.GetColoredText(false);

        // assert
        Assert.AreEqual(correct, result);
    }

    [TestMethod]
    [DataRow("<c val=\"#TooltipNumbers\" otherAtt=\"x\">18</c>", false, "<c val=\"123456\" otherAtt=\"x\">18</c>")]
    [DataRow("<c val=\"#TooltipNumbers\" otherAtt=\"x\">18</c>", true, "<c val=\"123456\" hlt-name=\"#TooltipNumbers\" otherAtt=\"x\">18</c>")]
    [DataRow("<c otherAtt=\"x\" val=\"#TooltipNumbers\">18</c>", false, "<c otherAtt=\"x\" val=\"123456\">18</c>")]
    [DataRow("<C  val=\"#TooltipNumbers\"  otherAtt=\"x\">18</c>", false, "<c val=\"123456\" otherAtt=\"x\">18</c>")]
    public void GetColoredText_WithReplacementOnTagWithOtherAttributes_KeepsOtherAttributes(string text, bool preserve, string correct)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance(text);
        descriptionParser.AddStyleConstantVarsWithReplacement("#TooltipNumbers", "123456", preserve);

        // act
        string result = descriptionParser.GetColoredText(false);

        // assert
        Assert.AreEqual(correct, result);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void GetColoredText_WithReplacementOnTagThatHasHltName_KeepsExistingHltName(bool preserve)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("<s val=\"123456\" hlt-name=\"StandardTooltipHeader\">Archon</s>");
        descriptionParser.AddStyleVarsWithReplacement("123456", "999999", preserve);

        // act
        string result = descriptionParser.GetColoredText(false);

        // assert
        Assert.AreEqual("<s val=\"999999\" hlt-name=\"StandardTooltipHeader\">Archon</s>", result);
    }

    [TestMethod]
    public void GetRawText_NoTags_ReturnsSameStringInstance()
    {
        // arrange
        string text = "Deals damage to nearby enemies.";
        GameStringParser descriptionParser = GameStringParser.GetInstance(text);

        // act
        string result = descriptionParser.GetRawText();

        // assert
        Assert.AreSame(text, result);
    }

    [TestMethod]
    public void GetColoredText_DescriptionLongerThanStackBuffer_ReturnsCorrectText()
    {
        // arrange
        string text = string.Concat(Enumerable.Repeat("Deal <c val=\"#TooltipNumbers\">120~~0.04~~</c> damage to <s val=\"StandardTooltipDetails\">enemies</s><n/>", 20));
        string correctColoredText = string.Concat(Enumerable.Repeat("Deal <c val=\"#TooltipNumbers\">120 (+4% per level)</c> damage to <s val=\"StandardTooltipDetails\">enemies</s><n/>", 20));
        string correctPlainText = string.Concat(Enumerable.Repeat("Deal 120 damage to enemies ", 20));
        GameStringParser descriptionParser = GameStringParser.GetInstance(text);

        // act
        string resultRaw = descriptionParser.GetRawText();
        string resultColoredText = descriptionParser.GetColoredText(true);
        string resultPlainText = descriptionParser.GetPlainText(false, false);

        // assert
        Assert.IsGreaterThan(1024, text.Length);
        Assert.AreEqual(text, resultRaw);
        Assert.AreEqual(correctColoredText, resultColoredText);
        Assert.AreEqual(correctPlainText, resultPlainText);
    }

    [TestMethod]
    [DataRow("~~")]
    [DataRow("~~abc")]
    [DataRow("##")]
    [DataRow("##abc")]
    public void GetText_StartsWithNonScalingOrNonErrorToken_ReturnsSameText(string text)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance(text);

        // act
        string resultRaw = descriptionParser.GetRawText();
        string resultPlainText = descriptionParser.GetPlainText(false, true);
        string resultColoredText = descriptionParser.GetColoredText(true);

        // assert
        Assert.AreEqual(text, resultRaw);
        Assert.AreEqual(text, resultPlainText);
        Assert.AreEqual(text, resultColoredText);
    }

    [TestMethod]
    [DataRow("<c val=\"#TooltipNumbers\">~~abc</c>", "~~abc")]
    [DataRow("<c val=\"#TooltipNumbers\">##abc</c>", "##abc")]
    [DataRow("a<n/>~~b", "a ~~b")]
    [DataRow("<c val=\"#TooltipNumbers\">a</c>~~b", "a~~b")]
    [DataRow("a~~0.04~~~~b", "a~~b")]
    public void GetPlainText_NonScalingOrNonErrorTokenAfterTag_TagIsNotKeptAsText(string text, string correctPlainText)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance(text);

        // act
        string resultRaw = descriptionParser.GetRawText();
        string resultPlainText = descriptionParser.GetPlainText(false, false);

        // assert
        Assert.AreEqual(text, resultRaw);
        Assert.AreEqual(correctPlainText, resultPlainText);
    }

    [TestMethod]
    [DataRow("<c val=\"#TooltipNumbers\">##ERROR##</c> damage", "<c val=\"#TooltipNumbers\">##ERROR##</c> damage", " damage", " damage", " damage")]
    [DataRow("<c val=\"#TooltipNumbers\">##ERROR##100</c> damage", "<c val=\"#TooltipNumbers\">##ERROR##100</c> damage", "<c val=\"#TooltipNumbers\">100</c> damage", "<c val=\"#TooltipNumbers\">100</c> damage", "100 damage")]
    [DataRow("<c val=\"#TooltipNumbers\">##ERROR##~~0.04~~</c> damage", "<c val=\"#TooltipNumbers\">##ERROR##~~0.04~~</c> damage", " damage", "<c val=\"#TooltipNumbers\"> (+4% per level)</c> damage", " damage")]
    [DataRow("Deal <c val=\"A\">5<c val=\"B\">##ERROR##</c></c> damage", "Deal <c val=\"A\">5</c><c val=\"B\">##ERROR##</c> damage", "Deal <c val=\"A\">5</c> damage", "Deal <c val=\"A\">5</c> damage", "Deal 5 damage")]
    [DataRow("<c val=\"#TooltipNumbers\">##ERROR##", "<c val=\"#TooltipNumbers\">##ERROR##</c>", "", "", "")]
    public void GetText_ErrorTokenFirstInTag_ErrorTokenNotKeptInColoredText(string text, string correctRaw, string correctColoredText, string correctColoredTextWithScaling, string correctPlainText)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance(text);

        // act
        string resultRaw = descriptionParser.GetRawText();
        string resultColoredText = descriptionParser.GetColoredText(false);
        string resultColoredTextWithScaling = descriptionParser.GetColoredText(true);
        string resultPlainText = descriptionParser.GetPlainText(false, false);

        // assert
        Assert.AreEqual(correctRaw, resultRaw);
        Assert.AreEqual(correctColoredText, resultColoredText);
        Assert.AreEqual(correctColoredTextWithScaling, resultColoredTextWithScaling);
        Assert.AreEqual(correctPlainText, resultPlainText);
    }

    [TestMethod]
    [DataRow("###ERROR## text", "# text")]
    [DataRow("a#####ERROR##b", "a###b")]
    [DataRow("<c val=\"#TooltipNumbers\">1###ERROR##</c> damage", "1# damage")]
    public void GetText_ErrorTokenAfterExtraHash_ErrorTokenIsFound(string text, string correctPlainText)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance(text);

        // act
        string resultRaw = descriptionParser.GetRawText();
        string resultPlainText = descriptionParser.GetPlainText(false, false);

        // assert
        Assert.AreEqual(text, resultRaw);
        Assert.AreEqual(correctPlainText, resultPlainText);
    }

    [TestMethod]
    [DataRow("5~~0.5~~% def", "5%~~0.5~~ def", "5% (+50% per level) def")]
    [DataRow("5~~0.5~~ abc% def", "5~~0.5~~ abc% def", "5 (+50% per level) abc% def")]
    public void GetText_PercentAfterScalingToken_OnlyMovesPercentThatIsRightAfterScalingToken(string text, string correctRaw, string correctPlainTextWithScaling)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance(text);

        // act
        string resultRaw = descriptionParser.GetRawText();
        string resultPlainTextWithScaling = descriptionParser.GetPlainText(false, true);

        // assert
        Assert.AreEqual(correctRaw, resultRaw);
        Assert.AreEqual(correctPlainTextWithScaling, resultPlainTextWithScaling);
    }

    [TestMethod]
    [DataRow(
        "restores <c val=\"#TooltipNumbers\">{{55:scaled(55.3,0.0400390625):0}}<c val=\"#ColorGray\">~~0.04~~</c></c> Health",
        "restores <c val=\"#TooltipNumbers\">{{55:scaled(55.3,0.0400390625):0}}</c><c val=\"#ColorGray\">~~0.04~~</c> Health",
        "restores <c val=\"#TooltipNumbers\">55</c> Health",
        "restores <c val=\"#TooltipNumbers\">55</c><c val=\"#ColorGray\"> (+4% per level)</c> Health",
        "restores 55 Health",
        "restores 55 (+4% per level) Health")]
    [DataRow(
        "by <c val=\"#TooltipNumbers\">{{25:scaled(25.2,0.050048828125):0}}%<c val=\"#ColorGray\">~~0.05~~</c></c>",
        "by <c val=\"#TooltipNumbers\">{{25:scaled(25.2,0.050048828125):0}}%</c><c val=\"#ColorGray\">~~0.05~~</c>",
        "by <c val=\"#TooltipNumbers\">25%</c>",
        "by <c val=\"#TooltipNumbers\">25%</c><c val=\"#ColorGray\"> (+5% per level)</c>",
        "by 25%",
        "by 25% (+5% per level)")] // the % is after the }}
    [DataRow(
        "gain a <c val=\"#TooltipNumbers\">{{1488:scaled(31,0.0400390625)*48:0}}<c val=\"#ColorGray\">~~0.04~~</c></c> point Shield",
        "gain a <c val=\"#TooltipNumbers\">{{1488:scaled(31,0.0400390625)*48:0}}</c><c val=\"#ColorGray\">~~0.04~~</c> point Shield",
        "gain a <c val=\"#TooltipNumbers\">1488</c> point Shield",
        "gain a <c val=\"#TooltipNumbers\">1488</c><c val=\"#ColorGray\"> (+4% per level)</c> point Shield",
        "gain a 1488 point Shield",
        "gain a 1488 (+4% per level) point Shield")]
    [DataRow(
        "deal <c val=\"#TooltipNumbers\">{{4:(scaled(5,0.0400390625)+(-3))*2:0}}<c val=\"#ColorGray\">~~0.04~~</c></c> damage",
        "deal <c val=\"#TooltipNumbers\">{{4:(scaled(5,0.0400390625)+(-3))*2:0}}</c><c val=\"#ColorGray\">~~0.04~~</c> damage",
        "deal <c val=\"#TooltipNumbers\">4</c> damage",
        "deal <c val=\"#TooltipNumbers\">4</c><c val=\"#ColorGray\"> (+4% per level)</c> damage",
        "deal 4 damage",
        "deal 4 (+4% per level) damage")] // a formula has operators and parentheses
    [DataRow(
        "deal <c val=\"#TooltipNumbers\">{{400:scaled(1100,0.0400390625)+scaled(-700,0.0400390625):0}}<c val=\"#ColorGray\">~~0.04~~</c></c> damage",
        "deal <c val=\"#TooltipNumbers\">{{400:scaled(1100,0.0400390625)+scaled(-700,0.0400390625):0}}</c><c val=\"#ColorGray\">~~0.04~~</c> damage",
        "deal <c val=\"#TooltipNumbers\">400</c> damage",
        "deal <c val=\"#TooltipNumbers\">400</c><c val=\"#ColorGray\"> (+4% per level)</c> damage",
        "deal 400 damage",
        "deal 400 (+4% per level) damage")] // more than one scaled number
    [DataRow(
        "regen <c val=\"#TooltipNumbers\">{{-13.76:scaledRegen(-0.8271484375,0.0400390625)*16:2}}<c val=\"#ColorGray\">~~0.04~~</c></c> Health",
        "regen <c val=\"#TooltipNumbers\">{{-13.76:scaledRegen(-0.8271484375,0.0400390625)*16:2}}</c><c val=\"#ColorGray\">~~0.04~~</c> Health",
        "regen <c val=\"#TooltipNumbers\">-13.76</c> Health",
        "regen <c val=\"#TooltipNumbers\">-13.76</c><c val=\"#ColorGray\"> (+4% per level)</c> Health",
        "regen -13.76 Health",
        "regen -13.76 (+4% per level) Health")] // a negative value
    [DataRow(
        "deals {{55:scaled(55.3,0.0400390625):0}}~~0.04~~ damage",
        "deals {{55:scaled(55.3,0.0400390625):0}}~~0.04~~ damage",
        "deals 55 damage",
        "deals 55 (+4% per level) damage",
        "deals 55 damage",
        "deals 55 (+4% per level) damage")] // not in a tag
    public void GetText_LevelExpressionExcludedFromAllButRawText_FormulaOnlyKeptInRawText(string text, string correctRaw, string correctColoredText, string correctColoredTextWithScaling, string correctPlainText, string correctPlainTextWithScaling)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance(text);

        // act
        string resultRaw = descriptionParser.GetRawText();
        string resultColoredText = descriptionParser.GetColoredText(false, false);
        string resultColoredTextWithScaling = descriptionParser.GetColoredText(true, false);
        string resultPlainText = descriptionParser.GetPlainText(false, false, false);
        string resultPlainTextWithScaling = descriptionParser.GetPlainText(false, true, false);

        // assert
        Assert.AreEqual(correctRaw, resultRaw);
        Assert.AreEqual(correctColoredText, resultColoredText);
        Assert.AreEqual(correctColoredTextWithScaling, resultColoredTextWithScaling);
        Assert.AreEqual(correctPlainText, resultPlainText);
        Assert.AreEqual(correctPlainTextWithScaling, resultPlainTextWithScaling);
    }

    [TestMethod]
    public void GetText_LevelExpressionByDefault_FormulaKeptInEveryOutput()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("restores <c val=\"#TooltipNumbers\">{{55:scaled(55.3,0.0400390625):0}}<c val=\"#ColorGray\">~~0.04~~</c></c> Health<n/>per second");

        // act
        string resultRaw = descriptionParser.GetRawText();
        string resultColoredText = descriptionParser.GetColoredText(false);
        string resultColoredTextWithScaling = descriptionParser.GetColoredText(true);
        string resultPlainText = descriptionParser.GetPlainText(false, false);
        string resultPlainTextWithNewlines = descriptionParser.GetPlainText(true, false);
        string resultPlainTextWithScaling = descriptionParser.GetPlainText(false, true);
        string resultPlainTextWithScalingWithNewlines = descriptionParser.GetPlainText(true, true);

        // assert
        Assert.AreEqual("restores <c val=\"#TooltipNumbers\">{{55:scaled(55.3,0.0400390625):0}}</c><c val=\"#ColorGray\">~~0.04~~</c> Health<n/>per second", resultRaw);
        Assert.AreEqual("restores <c val=\"#TooltipNumbers\">{{55:scaled(55.3,0.0400390625):0}}</c> Health<n/>per second", resultColoredText);
        Assert.AreEqual("restores <c val=\"#TooltipNumbers\">{{55:scaled(55.3,0.0400390625):0}}</c><c val=\"#ColorGray\"> (+4% per level)</c> Health<n/>per second", resultColoredTextWithScaling);
        Assert.AreEqual("restores {{55:scaled(55.3,0.0400390625):0}} Health per second", resultPlainText);
        Assert.AreEqual("restores {{55:scaled(55.3,0.0400390625):0}} Health<n/>per second", resultPlainTextWithNewlines);
        Assert.AreEqual("restores {{55:scaled(55.3,0.0400390625):0}} (+4% per level) Health per second", resultPlainTextWithScaling);
        Assert.AreEqual("restores {{55:scaled(55.3,0.0400390625):0}} (+4% per level) Health<n/>per second", resultPlainTextWithScalingWithNewlines);
    }

    [TestMethod]
    public void GetRawText_LevelExpressionExcluded_OnlyValueWritten()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("restores <c val=\"#TooltipNumbers\">{{55:scaled(55.3,0.0400390625):0}}<c val=\"#ColorGray\">~~0.04~~</c></c> Health");

        // act
        string result = descriptionParser.GetRawText(false);

        // assert
        Assert.AreEqual("restores <c val=\"#TooltipNumbers\">55</c><c val=\"#ColorGray\">~~0.04~~</c> Health", result);
    }

    [TestMethod]
    [DataRow("a {{55}} b")] // no formula or precision
    [DataRow("a {{55:scaled(1,1)}} b")] // no precision
    [DataRow("a {{55::0}} b")] // empty formula
    [DataRow("a {{55:scaled(1,1):}} b")] // empty precision
    [DataRow("a {{x:scaled(1,1):0}} b")] // the value isn't a number
    [DataRow("a {{5,5:scaled(1,1):0}} b")] // a comma value with the default locale
    [DataRow("a {{55:scaled(1,1):x}} b")] // the precision isn't a number
    [DataRow("a {{55:scaled(1,1):-1}} b")] // the precision is negative
    [DataRow("a {{55:scaled{1,1}:0}} b")] // braces in the formula
    [DataRow("a {{55:scaled(1,1):0} b")] // no closing }}
    [DataRow("a { b } c {")] // single braces
    public void GetText_NotALevelExpression_LeftAsText(string text)
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance(text);

        // act
        string resultRaw = descriptionParser.GetRawText();
        string resultPlainTextWithScaling = descriptionParser.GetPlainText(false, true);

        // assert
        Assert.AreEqual(text, resultRaw);
        Assert.AreEqual(text, resultPlainTextWithScaling);
    }

    [TestMethod]
    public void GetPlainText_LevelExpressionAfterAnExtraBrace_ExtraBraceIsText()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("a {{{55:scaled(55.3,0.0400390625):0}} b");

        // act
        string resultRaw = descriptionParser.GetRawText();
        string resultPlainText = descriptionParser.GetPlainText(false, false);
        string resultPlainTextWithoutFormula = descriptionParser.GetPlainText(false, false, false);

        // assert
        Assert.AreEqual("a {{{55:scaled(55.3,0.0400390625):0}} b", resultRaw);
        Assert.AreEqual("a {{{55:scaled(55.3,0.0400390625):0}} b", resultPlainText);
        Assert.AreEqual("a {55 b", resultPlainTextWithoutFormula);
    }

    [TestMethod]
    public void GetPlainText_LevelExpressionExcludedWithCommaAndDeDe_WritesValue()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("deals {{3,75:scaled(2.5,0.044921875)*1.5:2}}~~0,045~~ damage", StormLocale.DEDE);

        // act
        string result = descriptionParser.GetPlainText(false, true, false);

        // assert
        Assert.AreEqual("deals 3,75 (+4,5\u00A0% pro Stufe) damage", result); // a non-breaking space before the %
    }

    [TestMethod]
    public void GetColoredText_ScalingTagHasAttributes_AttributesKept()
    {
        // arrange
        GameStringParser descriptionParser = GameStringParser.GetInstance("deals <c val=\"#TooltipNumbers\">55<c val=\"#ColorGray\" other=\"x\">~~0.04~~</c></c> damage");

        // act
        string result = descriptionParser.GetColoredText(true);

        // assert
        Assert.AreEqual("deals <c val=\"#TooltipNumbers\">55</c><c val=\"#ColorGray\" other=\"x\"> (+4% per level)</c> damage", result);
    }
}
