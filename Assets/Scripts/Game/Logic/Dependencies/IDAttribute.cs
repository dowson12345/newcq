using System;
using System.Collections.Generic;
using System.Text;
/// <summary>
/// 字段绑定id，比如常量表可以字段和表id关联
/// </summary>
[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Property | AttributeTargets.Field, Inherited = false)]
public class IDAttribute : Attribute
{
    public int id;
    public IDAttribute(int id)
    {
        this.id = id;
    }
}
