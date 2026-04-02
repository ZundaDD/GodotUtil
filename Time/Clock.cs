using System;
using System.Collections.Generic;
using Godot;
using Godotool;
using GodotUtil.Attr;

namespace GodotUtil.Time;

[GlobalClass]
[CodeGen]
public partial class Clock : Node2D
{
    [QuickRef("I")] public static Clock Instance { get; private set; }

    public bool Paused { get; private set; } = false;

    public float TimeScale { get; set; } = 1f;

    public List<CountDownEvent> Events { get; private set; } = new();

    public List<TickEvent> Ticks { get; private set; } = new();

    public Clock() => Instance = this;

    public override void _ExitTree() => Instance = null;

    public override void _PhysicsProcess(double delta)
    {
        if (Paused) return;

        float scaleDelta = (float)(delta * TimeScale);

        int initialCount = Events.Count;
        for (int i = 0; i < initialCount; i++)
        {
            var @event = Events[i];

            @event.CountDown -= scaleDelta;
            @event.Tick?.Invoke(@event.SecondLeft);
            if (@event.CountDown <= 0) @event.Callback?.Invoke();
        }

        Events.RemoveAll(e => e.CountDown <= 0);

        Ticks.RemoveAll(e => !IsInstanceValid(e.Subscriber));
        foreach (var tick in Ticks)
        {
            tick.Callback?.Invoke(scaleDelta);
        }
    }

    public CountDownEvent Appoint(float seconds, Action callback)
    {
        var ce = new CountDownEvent(seconds, callback);
        Events.Add(ce);
        return ce;
    }

    public void Cancel(CountDownEvent ce) => Events.Remove(ce);

    public void Pause()
    {
        Log.I($"Clock {Name} Paused");
        Paused = true;
    }

    public void UnPause()
    {
        Log.I($"Clock {Name} Unpaused");
        Paused = false;
    }

    public void AppointTick(GodotObject subscriber, Action<double> callback)
    => Ticks.Add(new() { Subscriber = subscriber, Callback = callback });

}