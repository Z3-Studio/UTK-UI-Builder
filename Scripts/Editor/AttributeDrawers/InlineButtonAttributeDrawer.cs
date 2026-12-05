using UnityEditor;
using Z3.UIBuilder.Core;
using Z3.UIBuilder.Editor.ExtensionMethods;
using Z3.Utils.ExtensionMethods;

namespace Z3.UIBuilder.Editor
{
    public class InlineButtonAttributeDrawer : Z3AttributeDrawer<InlineButtonAttribute>
    {
        protected override bool CanDraw()
        {
            return SerializedProperty.propertyType != SerializedPropertyType.Generic
                && DeclaringMember.Exists(SerializedProperty, Attribute.MethodName);
        }

        protected override void Draw()
        {
            SerializedProperty property = SerializedProperty;
            string methodName = Attribute.MethodName;
            string text = Attribute.Text ?? methodName.ToNiceString();

            VisualElement.GetBaseField()?.Add(new InlineButtonView(text, () =>
            {
                Undo.RecordObject(property.serializedObject.targetObject, text);
                DeclaringMember.Invoke(property, methodName);
            }));
        }
    }
}
