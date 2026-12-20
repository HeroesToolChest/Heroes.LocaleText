namespace Heroes.LocaleText;

internal enum TextType
{
    Text = 0,
    StartTag,
    EndTag,
    SelfCloseTag,
    Newline,
    ScalingTag,
    ErrorTag,
    MissingEndTag,
    SpaceTag,
    LevelExpression,
}
