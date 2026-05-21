using Godot;

namespace GodotUtil.UI.Effect;

/// <summary>
/// 通用的UI动效，作用于Node2D和Control
/// </summary>
[GlobalClass]
public abstract partial class UIEffect : Node
{
    /// <summary>
    /// 是否循环执行
    /// </summary>
    [Export] public bool IsLoop { get; private set; }

    /// <summary>
    /// 动画时间
    /// </summary>
    [Export] public float TweenTime { get; private set; }

    /// <summary>
    /// 采样组件初始值
    /// </summary>
    /// <param name="control">插值对象</param>
    public abstract void Sample(CanvasItem control);

    /// <summary>
    /// 播放动效
    /// </summary>
    /// <param name="common">共用Tween</param>
    /// <param name="control">插值对象</param>
    /// <returns></returns>
    public abstract bool Play(Tween common, CanvasItem control);

    /// <summary>
    /// 立刻结束动效并恢复
    /// </summary>
    /// <param name="control">插值对象</param>
    public abstract void KillInst(CanvasItem control);

    /// <summary>
    /// 结束动效并动态恢复
    /// </summary>
    /// <param name="common">共用Tween</param>
    /// <param name="control">插值对象</param>
    /// <returns></returns>
    public abstract bool Kill(Tween common, CanvasItem control);
}