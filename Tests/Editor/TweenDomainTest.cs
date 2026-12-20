namespace SWeetJelly.Tween.Tests.EditMode
{
    using System;
    using NUnit.Framework;
    using SWeetJelly.Tween.Contract;
    using SWeetJelly.Tween.Domain;

    public sealed class TweenDomainTest
    {
        [Test]
        public void AbsoluteSamplePreservesCutsEndpointsAndOvershoot()
        {
            var easing = EasingFunctions.QuadIn;
            float At(float t) => TweenTiming.Sample(t, 2, 4, 10, 2, easing);
            Assert.That(At(1), Is.EqualTo(10));
            Assert.That(At(3), Is.EqualTo(8));
            Assert.That(At(4), Is.EqualTo(2));
            Assert.That(TweenTiming.Sample(2, 2, 2, 10, 2, easing), Is.EqualTo(2));
            Assert.That(TweenTiming.Sample(.5f, 0, 1, 0, 1, EasingFunctions.Get(EaseType.BackOut)), Is.GreaterThan(1));
            Assert.Throws<ArgumentOutOfRangeException>(() => At(float.NaN));
            Assert.Throws<ArgumentOutOfRangeException>(() => TweenTiming.Sample(2, 4, 2, 0, 1, easing));
            Assert.Throws<ArgumentNullException>(() => TweenTiming.Sample(2, 0, 2, 0, 1, null));
        }

        [Test]
        public void SignalUsesSecondsAndCyclePhaseWithoutHistory()
        {
            Assert.That(TweenSignal.Sine(1, 4), Is.EqualTo(1).Within(.00001));
            Assert.That(TweenSignal.Sine(-1, 4), Is.EqualTo(-1).Within(.00001));
            Assert.That(TweenSignal.Sine(4000, 4, .25f), Is.EqualTo(TweenSignal.Sine(1, 4)));
            Assert.Throws<ArgumentOutOfRangeException>(() => TweenSignal.Sine(1, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => TweenSignal.Sine(1, 1, float.NaN));
        }

        [Test]
        public void EasingMath_Clamp01_ClampsOutsideRange()
        {
            Assert.That(EasingMath.Clamp01(-1f), Is.EqualTo(0f));
            Assert.That(EasingMath.Clamp01(0.5f), Is.EqualTo(0.5f));
            Assert.That(EasingMath.Clamp01(2f), Is.EqualTo(1f));
        }

        [Test]
        public void EasingFunctionFactory_WithLinear_ClampsAndReturnsInput()
        {
            var easing = EasingFunctionFactory.Create(EaseType.Linear);

            Assert.That(easing.Evaluate(-1f), Is.EqualTo(0f));
            Assert.That(easing.Evaluate(0.25f), Is.EqualTo(0.25f).Within(0.0001f));
            Assert.That(easing.Evaluate(2f), Is.EqualTo(1f));
        }

        [Test]
        public void EasingFunctionFactory_WithQuadIn_ReturnsSquaredProgress()
        {
            var easing = EasingFunctionFactory.Create(EaseType.QuadIn);

            Assert.That(easing.Evaluate(0.5f), Is.EqualTo(0.25f).Within(0.0001f));
        }

        [Test]
        public void CustomEasingFunction_ClampsInputBeforeEvaluate()
        {
            var lastInput = -1f;
            var easing = new CustomEasingFunction(t =>
            {
                lastInput = t;
                return t;
            });

            Assert.That(easing.Evaluate(2f), Is.EqualTo(1f));
            Assert.That(lastInput, Is.EqualTo(1f));
        }

        [Test]
        public void CustomEasingFunction_WithNullEvaluator_ThrowsArgumentNullException()
        {
            var exception = AssertThrows<ArgumentNullException>(() =>
                new CustomEasingFunction(null));

            Assert.That(exception.ParamName, Is.EqualTo("evaluator"));
        }

        private static TException AssertThrows<TException>(Action action)
            where TException : Exception
        {
            try
            {
                action();
            }
            catch (TException exception)
            {
                return exception;
            }

            Assert.Fail($"Expected exception of type {typeof(TException).Name}.");
            return null;
        }
    }
}
