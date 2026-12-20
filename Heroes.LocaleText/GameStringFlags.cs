namespace Heroes.LocaleText;

internal readonly struct GameStringFlags
{
    public TagFlag ColorTags { get; init; }

    public TagFlag ScalingToken { get; init; }

    public TagFlag NewLineTag { get; init; }

    public TagFlag ErrorToken { get; init; }

    public TagFlag SpaceTag { get; init; }

    // Include keeps the whole level expression {{value:formula:precision}}, otherwise only its value is written
    public TagFlag LevelExpression { get; init; }
}
