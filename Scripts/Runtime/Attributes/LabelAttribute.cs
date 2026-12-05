namespace Z3.UIBuilder.Core
{
    /// <summary> Text of the label. Starting with $, the value of a member of the same object: [Label("$" + nameof(Name))] </summary>
    public sealed class LabelAttribute : Z3VisualElementAttribute
    {
        public const string MemberPrefix = "$";

        public string Text { get; }

        public LabelAttribute(string text) => Text = text;
    }
}
