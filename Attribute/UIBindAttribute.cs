using System;
using System.Diagnostics;

namespace GodotUtil.Attr;

/// <summary>
/// 适配类型
/// </summary>
public enum AdaptType
{
    /// <summary>
    /// 回调参数：(oldValue, newValue)
    /// 方法参数：(newValue)
    /// </summary>
    NewIntValue,
    NewLongValue,
    NewFloatValue,
    /// <summary>
    /// 回调参数：(oldValue, newValue)
    /// 赋值参数： = newValue
    /// </summary>
    NewIntAssign,
    NewLongAssign,
    NewFloatAssign,

    /// <summary>
    /// 回调参数：()
    /// 方法参数：(true)
    /// </summary>
    SetBoolTrue,
    /// <summary>
    /// 回调参数：()
    /// 方法参数：(false)
    /// </summary>
    SetBoolFalse,

    /// <summary>
    /// 回调参数：(...)
    /// 方法参数：()
    /// </summary>
    IgnoreValue,

    BoolRevert
}

/// <summary>
/// 挂载此属性启用自动回调订阅解绑生成，将生成Bind和UnBind函数，以及需要的外部依赖字段
/// </summary>
[Conditional("SOURCE_GENERATOR_ONLY")]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public class AutoUIAttribute() : Attribute { }

[Conditional("SOURCE_GENERATOR_ONLY")]
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public class MethodBindAttribute(string contextName) : Attribute
{
    public string ContextName { get; } = contextName;
}

[Conditional("SOURCE_GENERATOR_ONLY")]
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true, Inherited = true)]
public class ComponentBindAttribute(string contextName, string methodName) : Attribute
{
    public string ContextName { get; } = contextName;

    public string MethodName { get; } = methodName;
}

[Conditional("SOURCE_GENERATOR_ONLY")]
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true, Inherited = true)]
public class ComponentAdaptAttribute(string contextName, string methodName, AdaptType adaptType) : Attribute
{
    public string ContextName { get; } = contextName;

    public string MethodName { get; } = methodName;

    public AdaptType AdaptType { get; } = adaptType;
}

[Conditional("SOURCE_GENERATOR_ONLY")]
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true, Inherited = true)]

public class ComponentInitAttribute(string initFunc, params string[] parameter) : Attribute
{
    public string InitFunc { get; } = initFunc;
    public string[] Parameter { get; } = parameter;
}