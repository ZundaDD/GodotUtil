using System;
using System.Diagnostics;

namespace GodotUtil.Attr;

/// <summary>
/// 快速引用，用于为属性生成别名，可加static<br/>
/// 使用例：
/// <code>[QuickRef("I")] public X Instance { get; private set; }</code>
/// 生成例：
/// <code>public X I => Instance;</code>
/// </summary>
[Conditional("SOURCE_GENERATOR_ONLY")]
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class QuickRefAttribute : Attribute
{
    public QuickRefAttribute(string aka) { }
}