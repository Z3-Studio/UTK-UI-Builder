using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Z3.UIBuilder.Core;
using Z3.UIBuilder.Editor.ExtensionMethods;
using Z3.Utils.ExtensionMethods;

namespace Z3.UIBuilder.Editor
{
    public class ProgressBarAttributeDrawer : Z3AttributeDrawer<ProgressBarAttribute>
    {
        protected override bool CanDraw() => MemberInfo.IsAssignableFromAny(typeof(int), typeof(float));

        protected override void Draw()
        {
            SerializedProperty property = SerializedProperty;
            bool integer = property.propertyType == SerializedPropertyType.Integer;

            ProgressBarView view = new(property.displayName, Attribute.Min, Attribute.Max, integer);
            view.SetValueWithoutNotify(Read(property));

            view.RegisterValueChangedCallback(evt =>
            {
                if (integer)
                {
                    property.intValue = Mathf.RoundToInt(evt.newValue);
                }
                else
                {
                    property.floatValue = evt.newValue;
                }

                property.serializedObject.ApplyModifiedProperties();
            });

            view.TrackPropertyValue(property, changed => view.SetValueWithoutNotify(Read(changed)));
            VisualElement.ReplaceBaseField(view);

            float Read(SerializedProperty target) => integer ? target.intValue : target.floatValue;
        }
    }
}
