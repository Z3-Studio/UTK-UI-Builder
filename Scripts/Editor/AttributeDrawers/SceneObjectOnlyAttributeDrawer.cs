using System.Reflection;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Z3.UIBuilder.Core;
using Object = UnityEngine.Object;

namespace Z3.UIBuilder.Editor
{
    public class SceneObjectOnlyAttributeDrawer : Z3AttributeDrawer<SceneObjectOnlyAttribute>
    {
        protected override bool CanDraw() => MemberInfo is FieldInfo field && typeof(Object).IsAssignableFrom(field.FieldType);

        protected override void Draw()
        {
            ObjectField objectField = VisualElement.Q<ObjectField>();
            if (objectField == null)
                return;

            // Note: ObjectField has no option to refuse assets, so the change is undone
            objectField.RegisterValueChangedCallback(evt =>
            {
                if (evt.newValue != null && EditorUtility.IsPersistent(evt.newValue))
                {
                    objectField.value = evt.previousValue;
                }
            });
        }
    }
}
