using System;
using Godot;

namespace GodotUtil.Time;

public partial class TickEvent
{
    public GodotObject Subscriber;

    public Action<double> Callback;
}