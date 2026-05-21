namespace GodotUtil.Time;

/// <summary>
/// 时钟事件的抽象基类
/// </summary>
public abstract class ClockEvent
{
    /// <summary>
    /// 是否有效
    /// </summary>
    public abstract bool Valid { get; }

    /// <summary>
    /// 事件移除时触发
    /// </summary>
    public virtual void OnRemove() { }

    /// <summary>
    /// 每帧触发
    /// </summary>
    /// <param name="delta">帧长度</param>
    public virtual void OnTick(float delta) { }

    public bool TryRemove()
    {
        if (Valid) return false;
        OnRemove();
        return true;
    }
}