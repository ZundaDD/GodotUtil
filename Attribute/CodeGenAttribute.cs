using System;
using System.Diagnostics;

namespace GodotUtil.Attr;

/// <summary>
/// 使用此属性以开始类代码生成
/// </summary>
[Conditional("SOURCE_GENERATOR_ONLY")]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public class CodeGenAttribute : Attribute { }