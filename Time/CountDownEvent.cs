using System;

namespace GodotUtil.Time;

public partial class CountDownEvent(float seconds, Action callback) : ClockEvent
{
    public float CountDown = seconds;

    public Action Callback = callback;

    public Action<int> TickSecond;

    public Action<float> TickDelta;

    public int SecondLeft => (int)Math.Ceiling(CountDown);

    public override bool Valid => CountDown > 0;

    public override void OnRemove() => Callback?.Invoke();

    public override void OnTick(float delta)
    {
        CountDown -= delta;
        TickSecond?.Invoke(SecondLeft);
        TickDelta?.Invoke(delta);
    }
}