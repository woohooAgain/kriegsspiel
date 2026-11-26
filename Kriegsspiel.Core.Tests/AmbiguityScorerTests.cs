using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Orders;

public class AmbiguityScorerTests
{
    [Fact]
    public void CompleteOrder_HasZeroAmbiguity()
    {
        var order = Order(OrderIntent.Move, target: "B", deadline: 450);

        var actual = AmbiguityScorer.Breakdown(order);

        Assert.Equal(0.0, actual.Total);
        Assert.Equal(0.0, actual.MissingTarget);
        Assert.Equal(0.0, actual.MissingDeadline);
    }

    [Fact]
    public void MissingTarget_NonHold_AddsSeventyHundredths()
    {
        var order = Order(OrderIntent.Move, target: null, deadline: 450);

        Assert.Equal(0.70, AmbiguityScorer.Score(order), 6);
    }

    [Fact]
    public void MissingTarget_Hold_DoesNotAddWeight()
    {
        var order = Order(OrderIntent.Hold, target: null, deadline: 450);

        Assert.Equal(0.0, AmbiguityScorer.Score(order), 6);
    }

    [Fact]
    public void MissingTarget_Recon_AddsWeight()
    {
        var order = Order(OrderIntent.Recon, target: null, deadline: 450);

        Assert.Equal(0.70, AmbiguityScorer.Score(order), 6);
    }

    [Fact]
    public void MissingDeadline_Move_AddsFifteenHundredths()
    {
        var order = Order(OrderIntent.Move, target: "B", deadline: null);

        Assert.Equal(0.15, AmbiguityScorer.Score(order), 6);
    }

    [Fact]
    public void MissingDeadline_NonMove_DoesNotAddWeight()
    {
        Assert.Equal(0.0, AmbiguityScorer.Score(Order(OrderIntent.Hold, "B", null)), 6);
        Assert.Equal(0.0, AmbiguityScorer.Score(Order(OrderIntent.Recon, "B", null)), 6);
    }

    [Fact]
    public void MissingTargetAndDeadline_Accumulate()
    {
        var order = Order(OrderIntent.Move, target: null, deadline: null);

        var actual = AmbiguityScorer.Breakdown(order);

        Assert.Equal(0.70, actual.MissingTarget, 6);
        Assert.Equal(0.15, actual.MissingDeadline, 6);
        Assert.Equal(0.85, actual.Total, 6);
    }

    [Fact]
    public void LegacyScoringParameters_DoNotChangeV04Score()
    {
        var order = Order(OrderIntent.Move, target: "B", deadline: 450);
        var friction = new FrictionTable
        {
            Orders = new FrictionTable.OrderParameters
            {
                Ambiguity = new FrictionTable.AmbiguityWeights { MissingTarget = 0.4 }
            }
        };

        Assert.Equal(0.0, AmbiguityScorer.Score(order, friction), 6);
        Assert.Equal(0.0, AmbiguityScorer.Score(order, new OrderScoringContext(ReserveZoneId: "R")), 6);
    }

    [Fact]
    public void Score_IsPublicContract_MatchingBreakdownTotal()
    {
        var order = Order(OrderIntent.Move, target: null, deadline: null);

        var score = AmbiguityScorer.Score(order);

        Assert.Equal(0.85, score, 6);
        Assert.Equal(AmbiguityScorer.Breakdown(order).Total, score, 6);
    }

    private static Order Order(OrderIntent intent, string? target, int? deadline) => new()
    {
        ToUnitId = "U1",
        Intent = intent,
        TargetZoneId = target,
        NotLaterThan = deadline
    };
}
