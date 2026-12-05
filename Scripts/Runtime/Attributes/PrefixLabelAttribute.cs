namespace Z3.UIBuilder.Core
{
    /// <summary> Text before the input. Ex: [PrefixLabel("$")] </summary>
    public sealed class PrefixLabelAttribute : Z3VisualElementAttribute
    {
        public string Text { get; }

        public PrefixLabelAttribute(string text) => Text = text;
    }
}
