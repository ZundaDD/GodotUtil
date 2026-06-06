using System;
using Godot;

namespace GodotUtil.UI.Component;

public abstract partial class ListGridViewItem<T> : Control
{
    public T Data { get; private set; }

    public Action OnItemSelected;

    public virtual void Bind(T data) => Data = data;
}