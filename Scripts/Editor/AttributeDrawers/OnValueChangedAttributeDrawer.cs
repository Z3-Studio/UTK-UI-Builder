using UnityEditor.UIElements;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    public class OnValueChangedAttributeDrawer : Z3AttributeDrawer<OnValueChangedAttribute>
    {
        protected override bool CanDraw() => DeclaringMember.Exists(SerializedProperty, Attribute.MethodName);

        protected override void Draw()
        {
            string methodName = Attribute.MethodName;
            VisualElement.TrackPropertyValue(SerializedProperty, property => DeclaringMember.Invoke(property, methodName));
        }
    }
}
