using System;

namespace GodotUtil.Time;

public partial class CountDownEvent
{
    public float CountDown;

    public Action Callback;

    public Action<int> Tick;

    public int SecondLeft => (int)Math.Ceiling(CountDown);

    public CountDownEvent(float seconds, Action callback)
    {
        Callback = callback;
        CountDown = seconds;
    }

}