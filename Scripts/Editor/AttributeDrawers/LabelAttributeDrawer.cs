using System;
using UnityEditor;
using UnityEngine.UIElements;
using Z3.UIBuilder.Core;
using Z3.UIBuilder.Editor.ExtensionMethods;

namespace Z3.UIBuilder.Editor
{
    public class LabelAttributeDrawer : Z3AttributeDrawer<LabelAttribute>
    {
        protected override void Draw()
        {
            Action<string> setText = null;

            // Classes and lists: foldout
            if (SerializedProperty.propertyType == SerializedPropertyType.Generic)
            {
                Foldout foldout = VisualElement.Q<Foldout>();
                if (foldout != null)
                {
                    setText = text => foldout.text = text;
                }
            }
            else
            {
                Label label = VisualElement.Q<Label>(className: BaseField<int>.labelUssClassName);
                if (label != null)
                {
                    setText = text => label.text = text;
                }
            }

            if (setText == null)
                return;

            string labelText = Attribute.Text;
            if (!labelText.StartsWith(LabelAttribute.MemberPrefix))
            {
                setText(labelText);
                return;
            }

            SerializedProperty property = SerializedProperty;
            string memberName = labelText.Substring(LabelAttribute.MemberPrefix.Length);

            if (DeclaringMember.Exists(property, memberName))
            {
                VisualElement.RegisterUpdate(() => setText(DeclaringMember.GetValue(property, memberName)?.ToString()));
            }
        }
    }
}
