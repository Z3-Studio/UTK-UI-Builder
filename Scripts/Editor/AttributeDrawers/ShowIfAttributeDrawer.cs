using UnityEditor;
using UnityEngine.UIElements;
using Z3.UIBuilder.Core;
using Z3.UIBuilder.Editor.ExtensionMethods;

namespace Z3.UIBuilder.Editor
{
    public class ShowIfAttributeDrawer : Z3AttributeDrawer<ShowIfAttribute>
    {
        protected override bool CanDraw() => DeclaringMember.Exists(SerializedProperty, Attribute.MemberName);

        protected override void Draw()
        {
            SerializedProperty property = SerializedProperty;
            ShowIfAttribute attribute = Attribute;
            VisualElement field = VisualElement;

            field.RegisterUpdate(() =>
            {
                // Wrapped by [BoxProperty]: hides the box too
                VisualElement target = field.parent is BoxView ? field.parent : field;
                target.style.display = DeclaringMember.IsTrue(property, attribute.MemberName, attribute.Value) ? DisplayStyle.Flex : DisplayStyle.None;
            });
        }
    }
}
