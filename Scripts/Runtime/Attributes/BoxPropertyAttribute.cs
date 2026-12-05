using System;

namespace Z3.UIBuilder.Core
{
    /// <summary> On a class or struct, boxes every field of that type </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = true)]
    public sealed class BoxPropertyAttribute : Z3VisualElementAttribute { }
}
