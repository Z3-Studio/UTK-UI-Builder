namespace Z3.UIBuilder.Core
{
    /// <summary> Dropdown with the values of a field, property or method of the same object </summary>
    public sealed class ValueDropdownAttribute : Z3VisualElementAttribute
    {
        public string MemberName { get; }

        public ValueDropdownAttribute(string memberName) => MemberName = memberName;
    }
}
