using UnityEngine;
using Z3.UIBuilder.Core;
using Z3.UIBuilder.Editor.ExtensionMethods;
using Z3.Utils.ExtensionMethods;

namespace Z3.UIBuilder.Editor
{
    public class VectorSliderAttributeDrawer : Z3AttributeDrawer<VectorSliderAttribute>
    {
        protected override bool CanDraw() => MemberInfo.IsAssignableFromAny(typeof(Vector2), typeof(Vector2Int), typeof(Vector3), typeof(Vector3Int), typeof(Vector4));

        protected override void Draw() => VisualElement.ReplaceBaseField(new VectorSliderView(SerializedProperty, Attribute.Min, Attribute.Max, Attribute.ShowValue));
    }
}
