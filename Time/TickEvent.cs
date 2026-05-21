using System;
using Godot;

namespace GodotUtil.Time;

public partial class ObjectTickEvent(GodotObject subscriber, Action<double> callback) : ClockEvent
{
    public GodotObject Subscriber = subscriber;

    public Action<double> Callback = callback;

    public override bool Valid => GodotObject.IsInstanceValid(Subscriber);

    public override void OnTick(float delta) => Callback?.Invoke(delta);
}