using System;
using System.Diagnostics;

namespace GodotUtil.Attr;

[Conditional("SOURCE_GENERATOR_ONLY")]

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class ObservablePropertyAttribute(string validate = null, string type = null) : Attribute
{
    public string Validate { get; set; } = validate;

    public string Type { get; set; } = type;
}

[Conditional("SOURCE_GENERATOR_ONLY")]
[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class ObservableClampPropertyAttribute(string minimum = null, string maximum = null, string type = null) : Attribute
{
    public string Minimum { get; set; } = minimum;

    public string Maximum { get; set; } = maximum;

    public string Type { get; set; } = type;
}