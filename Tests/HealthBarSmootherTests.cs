using Xunit;

namespace GrimmRace.Tests;

public class HealthBarSmootherTests
{
    [Fact]
    public void Update_Moves_Toward_Target_Without_Jumping()
    {
        var smoother = new HealthBarSmoother { Displayed = 100f };

        smoother.Update(90f, 0.016f);

        Assert.True(smoother.Displayed > 90f);
        Assert.True(smoother.Displayed < 100f);
    }

    [Fact]
    public void Update_Never_Overshoots_Target()
    {
        var smoother = new HealthBarSmoother { Displayed = 100f };

        for (int i = 0; i < 100; i++)
        {
            smoother.Update(90f, 0.016f);
        }

        Assert.True(smoother.Displayed >= 90f);
    }

    [Fact]
    public void Update_After_Long_Time_Equals_Target()
    {
        var smoother = new HealthBarSmoother { Displayed = 100f };

        smoother.Update(90f, 5f);

        Assert.Equal(90f, smoother.Displayed, 0.01);
    }

    [Fact]
    public void Update_Is_Frame_Rate_Independent()
    {
        var oneStep = new HealthBarSmoother { Displayed = 100f };
        oneStep.Update(90f, 1f);

        var twoSteps = new HealthBarSmoother { Displayed = 100f };
        twoSteps.Update(90f, 0.5f);
        twoSteps.Update(90f, 0.5f);

        Assert.Equal(oneStep.Displayed, twoSteps.Displayed, 0.01);
    }

    [Fact]
    public void Snap_Sets_Displayed_Exactly()
    {
        var smoother = new HealthBarSmoother();

        smoother.Snap(100f);

        Assert.Equal(100f, smoother.Displayed);
    }
}