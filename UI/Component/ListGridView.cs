using System;
using Godot;
using GodotUtil.Util;
using GodotUtil.Collection;

namespace GodotUtil.UI.Component;

/// <summary>
/// 为列表设置可观测的视图
/// </summary>
public abstract partial class ListGridView<TData, TUI> : GridContainer where TUI : ListGridViewItem<TData>
{
    /// <summary>
    /// 将要生成的样品
    /// </summary>
    [Export] public PackedScene Example { get; set; }

    private ObservableList<TData> targetList;

    /// <summary>
    /// 某个元素被选择
    /// 参数：(组件引用, 索引号)
    /// </summary>
    public Action<TUI, int> OnItemSelected;

    public virtual void UnBind()
    {
        ClearItems();
        targetList = null;
    }

    public virtual void Bind(ObservableList<TData> list)
    {
        if (targetList != null)
        {
            Log.Err($"{Name} targetList not null, please use UnBind() first");
            return;
        }
        targetList = list;

        //处理初始元素
        foreach (var item in list) AddItem(item);

        targetList.OnCollectionCleared += ClearItems;

        //这里默认都是加入到末尾，所以不处理idx参数
        targetList.OnCollectionInserted += (_, item) => AddItem(item);

        targetList.OnCollectionRemoved += (idx, item) =>
        {
            var obj = GetChild(idx);
            obj.QueueFree();
        };
    }

    private void AddItem(TData item)
    {
        var obj = Example.Instantiate<TUI>();
        if (obj == null) Log.Err($"Failed to instantiate object of type {typeof(TUI).Name}");
        AddChild(obj);
        BindItem(item, obj);
    }

    private void ClearItems()
    {
        var children = GetChildren();
        for (int i = children.Count - 1; i >= 0; i--)
        {
            children[i].QueueFree();
        }
    }

    /// <summary>
    /// 绑定UI对象和数据对象，默认执行UI对象的Bind和选择回调绑定
    /// </summary>
    /// <param name="item">数据对象</param>
    /// <param name="uiElement">UI对象</param>
    protected virtual void BindItem(TData item, TUI uiElement)
    {
        uiElement.Bind(item);
        uiElement.OnItemSelected += () => OnItemSelected?.Invoke(uiElement, uiElement.GetIndex());
    }
}