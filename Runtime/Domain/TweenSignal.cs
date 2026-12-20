using System;

namespace SWeetJelly.Tween.Domain
{
    /// <summary>Stateless oscillation. Time is in seconds, phase in cycles.</summary>
    public static class TweenSignal
    {
        public static float Sine(float seconds, float period, float phase = 0)
        {
            if (!float.IsFinite(seconds)) throw new ArgumentOutOfRangeException(nameof(seconds));
            if (!float.IsFinite(period) || period <= 0) throw new ArgumentOutOfRangeException(nameof(period));
            if (!float.IsFinite(phase)) throw new ArgumentOutOfRangeException(nameof(phase));
            double cycles = ((double)seconds / period) % 1 + phase % 1;
            return (float)Math.Sin(2 * Math.PI * cycles);
        }
    }
}
