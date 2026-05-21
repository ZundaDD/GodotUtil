using System;
using System.Diagnostics;

namespace GodotUtil.Attr;

[Conditional("SOURCE_GENERATOR_ONLY")]

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class ObservablePropertyAttribute : Attribute
{
    public string Validate { get; set; }
    public ObservablePropertyAttribute(string validate = null) => Validate = validate;
}

[Conditional("SOURCE_GENERATOR_ONLY")]
[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class ObservableClampPropertyAttribute : Attribute
{
    public ObservableClampPropertyAttribute(string minimum = null, string maximum = null) { }
}