namespace Kriegsspiel.Core.Content;

public sealed class FrictionTable
{
    public HqParameters Hq { get; init; } = new();
    public OrderParameters Orders { get; init; } = new();
    public CombatParameters Combat { get; init; } = new();
    public ReconParameters Recon { get; init; } = new();
    public ReportParameters Reports { get; init; } = new();

    public double AmbiguityWeight => Orders.Ambiguity.MissingTarget;
    public double LiteralismWeight => Orders.Traits.Literalism;
    public double CautionWeight => Orders.Traits.Caution;
    public int CourierBaseDelayMinutes => Hq.DefaultDeliveryTimeMinutes;
    public int FieldCourierDelayMinutes => Hq.DefaultReturnTimeMinutes;
    public double CourierLostBase => Hq.CourierLossBase;
    public double CourierLostPerKm => Hq.CourierLossPerKm;
    public double CombatLethality => Combat.LethalitySelf;
    public int ReportBaseDelayMinutes => Reports.BaseDelayMinutes;
    public int ReportJitterMinutes => Reports.JitterMinutes;

    public sealed class HqParameters
    {
        public int Couriers { get; init; } = 2;
        public int CourierReplacementMinutes { get; init; } = 60;
        public int DefaultDeliveryTimeMinutes { get; init; } = 25;
        public int DefaultReturnTimeMinutes { get; init; } = 25;
        public double CourierLossBase { get; init; } = 0.05;
        public double CourierLossPerKm { get; init; } = 0.01;
        public double CourierLossHostileBonus { get; init; } = 0.10;
        public double ReportLossBase { get; init; } = 0.03;
    }

    public sealed class OrderParameters
    {
        public double P0 { get; init; } = 0.03;
        public double PMin { get; init; } = 0.03;
        public double PMax { get; init; } = 0.90;
        public string PMinModifierType { get; init; } = "Additive";
        public AmbiguityWeights Ambiguity { get; init; } = new();
        public TraitCoefficients Traits { get; init; } = new();
    }

    public sealed class AmbiguityWeights
    {
        public double MissingTarget { get; init; } = 0.7;
        public double VagueFormulation { get; init; } = 0.25;
        public double MissingDeadline { get; init; } = 0.1;
        public double MissingReportTime { get; init; } = 0.1;
        public double PerBranch { get; init; } = 0.05;
    }

    public sealed class TraitCoefficients
    {
        public double Literalism { get; init; } = 0.15;
        public double Caution { get; init; } = 0.10;
        public double Initiative { get; init; } = 0.10;
    }

    public sealed class CombatParameters
    {
        public double LethalitySelf { get; init; } = 0.35;
        public double LethalityEnemy { get; init; } = 0.35;
        public PositionMultipliers Position { get; init; } = new();
        public double TerrainDefenseFactor { get; init; } = 0.1;
        public double AmmoConsumptionPerTick { get; init; } = 5.0;
    }

    public sealed class PositionMultipliers
    {
        public double March { get; init; } = 0.5;
        public double Attack { get; init; } = 1.0;
        public double Defense { get; init; } = 1.3;
    }

    public sealed class ReconParameters
    {
        public double DetectionBase { get; init; } = 0.2;
        public double DetectionObservabilityWeight { get; init; } = 0.15;
        public double OpDetectionBonus { get; init; } = 0.0;
        public double CamouflageStealthBonus { get; init; } = 0.15;
        public double DetectionMin { get; init; } = 0.05;
        public double DetectionMax { get; init; } = 0.95;
        public double SuccessBase { get; init; } = 0.5;
        public double UnconsciousFailBase { get; init; } = 0.3;
        public double UnconsciousFailCap { get; init; } = 0.8;
        public int FactKeyWindowMinutes { get; init; } = 30;
    }

    public sealed class ReportParameters
    {
        public int BaseDelayMinutes { get; init; } = 20;
        public int JitterMinutes { get; init; } = 20;
        public double StrengthNoise { get; init; } = 0.25;
        public double HonestyDistortionPerLevel { get; init; } = 0.15;
        public double ObserverError { get; init; } = 0.1;
        public int QuerySilenceMinutes { get; init; } = 60;
        public int ImpossibleReactionPenaltyMinutes { get; init; } = 30;
    }
}
