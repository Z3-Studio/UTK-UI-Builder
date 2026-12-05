namespace Z3.UIBuilder.Core
{
    /// <summary> Vector with a slider per axis, one axis per line </summary>
    public sealed class VectorSliderAttribute : Z3VisualElementAttribute
    {
        public float Min { get; }
        public float Max { get; }
        public bool ShowValue { get; } = true;

        public VectorSliderAttribute(float min, float max)
        {
            Min = min;
            Max = max;
        }
    }
}
