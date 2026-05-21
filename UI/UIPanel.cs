using Godot;

namespace GodotUtil.UI;

/// <summary>
/// UI面板，是UI栈管理的基础单位
/// </summary>
[GlobalClass]
public abstract partial class UIPanel : Control
{
    /// <summary>
    /// 打开面板
    /// </summary>
    public abstract void OnOpen();

    /// <summary>
    /// 关闭面板
    /// </summary>
    public abstract void OnClose();
}