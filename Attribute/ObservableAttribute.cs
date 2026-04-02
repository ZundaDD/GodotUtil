using System;

namespace GodotUtil.Attr;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class ObservablePropertyAttribute : Attribute
{
    public string Validate { get; set; }
    public ObservablePropertyAttribute(string validate = null) => Validate = validate;
}

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class ObservableClampPropertyAttribute : ObservablePropertyAttribute
{
    public ObservableClampPropertyAttribute(string minimum = null, string maximum = null, string validate = null) : base(validate) { }
}