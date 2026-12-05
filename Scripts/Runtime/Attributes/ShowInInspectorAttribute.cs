using System;

namespace Z3.UIBuilder.Core
{
    /// <summary> Shows members that aren't serialized, like properties. With [ReadOnly] it can't be changed </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public sealed class ShowInInspectorAttribute : Z3InspectorMemberAttribute { }
}
