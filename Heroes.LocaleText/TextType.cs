namespace Heroes.LocaleText;

internal enum TextType
{
    Text = 0,
    StartTag,
    EndTag,
    SelfCloseTag,
    Newline,
    ScalingToken,
    ErrorToken,
    MissingEndTag,
    SpaceTag,
    LevelExpression,
}
