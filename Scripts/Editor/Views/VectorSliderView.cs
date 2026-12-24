using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Z3.UIBuilder.Editor
{
    /// <summary> Vector with a slider per axis </summary>
    public class VectorSliderView : VisualElement
    {
        public VectorSliderView(SerializedProperty property, float min, float max, bool showValue)
        {
            Label label = new(property.displayName);
            label.style.marginLeft = 3f;
            Add(label);

            SerializedProperty axis = property.Copy();
            SerializedProperty end = property.GetEndProperty();

            for (bool hasNext = axis.Next(true); hasNext && !SerializedProperty.EqualContents(axis, end); hasNext = axis.Next(false))
            {
                SerializedProperty axisProperty = axis.Copy();
                BindableElement slider;

                if (axisProperty.propertyType == SerializedPropertyType.Integer)
                {
                    slider = new SliderInt(axisProperty.displayName, (int)min, (int)max) { showInputField = showValue };
                }
                else
                {
                    slider = new Slider(axisProperty.displayName, min, max) { showInputField = showValue };
                }

                slider.AddToClassList(BaseField<float>.alignedFieldUssClassName);
                slider.style.marginLeft = 15f;
                slider.BindProperty(axisProperty);
                Add(slider);
            }
        }
    }
}
