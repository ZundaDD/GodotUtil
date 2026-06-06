using System;

namespace GodotUtil.Attr;

/// <summary>
/// 事件总线类打上的属性，用于简化<see cref="Signal"/>的调用和监听<br/>
/// 本身无意义
/// </summary>
[AttributeUsage(AttributeTargets.Enum, AllowMultiple = false, Inherited = false)]
public class EventBusAttribute : Attribute { }

/// <summary>
/// 生成事件打上的属性，自定义参数
/// </summary>
[AttributeUsage(AttributeTargets.All, AllowMultiple = false, Inherited = false)]
#pragma warning disable CS9113
public class EventAttribute(params string[] _) : Attribute { }
#pragma warning restore CS9113