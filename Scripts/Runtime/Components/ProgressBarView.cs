using UnityEngine;
using UnityEngine.UIElements;

namespace Z3.UIBuilder
{
    /// <summary> Number as a bar, changed by dragging </summary>
    public class ProgressBarView : BaseField<float>
    {
        private readonly ProgressBar bar;
        private readonly bool wholeNumbers;

        public ProgressBarView(string label, float min, float max, bool wholeNumbers = false) : this(label, new ProgressBar { lowValue = min, highValue = max }, wholeNumbers) { }

        private ProgressBarView(string label, ProgressBar bar, bool wholeNumbers) : base(label, bar)
        {
            this.bar = bar;
            this.wholeNumbers = wholeNumbers;
            AddToClassList(alignedFieldUssClassName);

            // Drag
            bar.RegisterCallback<PointerDownEvent>(evt =>
            {
                bar.CapturePointer(evt.pointerId);
                SetFromPointer(evt.position);
            });

            bar.RegisterCallback<PointerMoveEvent>(evt =>
            {
                if (bar.HasPointerCapture(evt.pointerId))
                {
                    SetFromPointer(evt.position);
                }
            });

            bar.RegisterCallback<PointerUpEvent>(evt => bar.ReleasePointer(evt.pointerId));
        }

        public override void SetValueWithoutNotify(float newValue)
        {
            base.SetValueWithoutNotify(newValue);
            bar.value = newValue;
            bar.title = newValue.ToString(wholeNumbers ? "0" : "0.##");
        }

        private void SetFromPointer(Vector2 position)
        {
            float progress = Mathf.Clamp01(bar.WorldToLocal(position).x / bar.layout.width);
            float newValue = Mathf.Lerp(bar.lowValue, bar.highValue, progress);
            value = wholeNumbers ? Mathf.Round(newValue) : newValue;
        }
    }
}
