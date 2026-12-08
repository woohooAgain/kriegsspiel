namespace Kriegsspiel.Core.Content;

public sealed class FrictionTable
{
    public HqParameters Hq { get; init; } = new();
    public CombatParameters Combat { get; init; } = new();

    public sealed class HqParameters
    {
        public int Couriers { get; init; } = 2;
        public int DefaultDeliveryTimeMinutes { get; init; } = 25;
        public int DefaultReturnTimeMinutes { get; init; } = 25;
        public double CourierLossBase { get; init; } = 0.05;
        public double ReportLossBase { get; init; } = 0.03;
    }

    public sealed class CombatParameters
    {
        public PositionMultipliers Position { get; init; } = new();
        public double TerrainDefenseFactor { get; init; } = 0.1;
    }

    public sealed class PositionMultipliers
    {
        public double March { get; init; } = 0.5;
        public double Attack { get; init; } = 1.0;
        public double Defense { get; init; } = 1.3;
    }
}
