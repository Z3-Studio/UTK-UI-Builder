namespace Z3.UIBuilder.Core
{
    /// <summary> Hides the field while a field, property or method of the same object is equal to the value. Without value: true or not null </summary>
    public sealed class HideIfAttribute : Z3VisualElementAttribute
    {
        public string MemberName { get; }
        public object Value { get; }

        public HideIfAttribute(string memberName) : this(memberName, true) { }

        public HideIfAttribute(string memberName, object value)
        {
            MemberName = memberName;
            Value = value;
        }
    }
}
