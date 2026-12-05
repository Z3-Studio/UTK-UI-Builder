using System.Reflection;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Z3.UIBuilder.Core;
using Object = UnityEngine.Object;

namespace Z3.UIBuilder.Editor
{
    public class AssetOnlyAttributeDrawer : Z3AttributeDrawer<AssetOnlyAttribute>
    {
        protected override bool CanDraw() => MemberInfo is FieldInfo field && typeof(Object).IsAssignableFrom(field.FieldType);

        protected override void Draw()
        {
            ObjectField objectField = VisualElement.Q<ObjectField>();
            if (objectField == null)
                return;

            objectField.allowSceneObjects = false;
        }
    }
}
