namespace Z3.UIBuilder.Core
{
    /// <summary> Disables the field while a field, property or method of the same object is equal to the value. Without value: true or not null </summary>
    public sealed class DisableIfAttribute : Z3VisualElementAttribute
    {
        public string MemberName { get; }
        public object Value { get; }

        public DisableIfAttribute(string memberName) : this(memberName, true) { }

        public DisableIfAttribute(string memberName, object value)
        {
            MemberName = memberName;
            Value = value;
        }
    }
}
