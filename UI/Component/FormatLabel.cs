using Godot;

namespace GodotUtil.UI.Component;

[GlobalClass]
public partial class FormatLabel : RichTextLabel
{
    [Export] public string FormatString { get; set; }

    private object[] previous_content = null;

    public void SetText(params object[] content)
    {
        previous_content = content;
        Text = string.Format(FormatString, content);
    }

    public void SetTextAt(int index, object obj)
    {
        previous_content[index] = obj;
        Text = string.Format(FormatString, previous_content);
    }

    public void SetTextAtFirst(object obj) => SetTextAt(0, obj);

    public void SetTextAtSecond(object obj) => SetTextAt(1, obj);

    public void SetTextAtThird(object obj) => SetTextAt(2, obj);
}