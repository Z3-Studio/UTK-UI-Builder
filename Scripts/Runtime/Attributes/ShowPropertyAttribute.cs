using System;

namespace Z3.UIBuilder.Core
{
    /// <summary> Shows members that aren't serialized, like properties </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public sealed class ShowPropertyAttribute : Z3InspectorMemberAttribute { }
}
