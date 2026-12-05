namespace Z3.UIBuilder.Core
{
    /// <summary> Shows the field while a field, property or method of the same object is equal to the value. Without value: true or not null </summary>
    public sealed class ShowIfAttribute : Z3VisualElementAttribute
    {
        public string MemberName { get; }
        public object Value { get; }

        public ShowIfAttribute(string memberName) : this(memberName, true) { }

        public ShowIfAttribute(string memberName, object value)
        {
            MemberName = memberName;
            Value = value;
        }
    }
}
