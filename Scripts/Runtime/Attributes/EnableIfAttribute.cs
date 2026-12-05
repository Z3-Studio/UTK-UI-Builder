namespace Z3.UIBuilder.Core
{
    /// <summary> Enables the field while a field, property or method of the same object is equal to the value. Without value: true or not null </summary>
    public sealed class EnableIfAttribute : Z3VisualElementAttribute
    {
        public string MemberName { get; }
        public object Value { get; }

        public EnableIfAttribute(string memberName) : this(memberName, true) { }

        public EnableIfAttribute(string memberName, object value)
        {
            MemberName = memberName;
            Value = value;
        }
    }
}
