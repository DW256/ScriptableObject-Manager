using System;

namespace DW256.ScriptableObjectManager.Validation
{
    [AttributeUsage(AttributeTargets.Field, Inherited = true)]
    public sealed class RequiredAttribute : Attribute
    {
    }
}
