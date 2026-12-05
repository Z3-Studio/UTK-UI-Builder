namespace Z3.UIBuilder.Core
{
    /// <summary> Calls a method of the same object when the field changes in the inspector </summary>
    public sealed class OnValueChangedAttribute : Z3VisualElementAttribute
    {
        public string MethodName { get; }

        public OnValueChangedAttribute(string methodName) => MethodName = methodName;
    }
}
