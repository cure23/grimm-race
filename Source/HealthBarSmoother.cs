using System;

namespace GrimmRace;

public class HealthBarSmoother
{
    public float Displayed { get; set; }

    public void Update(float target, float dt)
    {
        float fraction = 1f - MathF.Exp(-Tuning.BarSmoothing * dt);
        Displayed += (target - Displayed) * fraction;

        if (MathF.Abs(Displayed - target) < 0.01f)
        {
            Displayed = target;
        }
    }

    public void Snap(float value)
    {
        Displayed = value;
    }
}