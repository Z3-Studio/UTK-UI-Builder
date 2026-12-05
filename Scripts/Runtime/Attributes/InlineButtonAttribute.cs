using System;

namespace Z3.UIBuilder.Core
{
    /// <summary> Button after the input that calls a method of the same object </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = true)]
    public sealed class InlineButtonAttribute : Z3VisualElementAttribute
    {
        public string MethodName { get; }
        public string Text { get; }

        public InlineButtonAttribute(string methodName, string text = null)
        {
            MethodName = methodName;
            Text = text;
        }
    }
}
