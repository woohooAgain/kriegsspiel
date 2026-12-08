namespace Kriegsspiel.Core.Content;

public enum ObjectiveType
{
    HoldZone
}

public enum ControlState
{
    Achieved,
    Contested,
    Failed
}

public sealed class Objective
{
    public ObjectiveType Type { get; init; }
    public string? Zone { get; init; }
    public double Weight { get; init; } = 1.0;
}
