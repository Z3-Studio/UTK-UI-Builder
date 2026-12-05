namespace Z3.UIBuilder.Core
{
    /// <summary> Text after the input. Ex: [SuffixLabel("m/s")] </summary>
    public sealed class SuffixLabelAttribute : Z3VisualElementAttribute
    {
        public string Text { get; }

        public SuffixLabelAttribute(string text) => Text = text;
    }
}
