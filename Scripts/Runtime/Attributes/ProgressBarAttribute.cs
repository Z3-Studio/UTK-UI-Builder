namespace Z3.UIBuilder.Core
{
    /// <summary> Number as a bar, changed by dragging </summary>
    public sealed class ProgressBarAttribute : Z3VisualElementAttribute
    {
        public float Min { get; }
        public float Max { get; }

        public ProgressBarAttribute(float min, float max)
        {
            Min = min;
            Max = max;
        }
    }
}
