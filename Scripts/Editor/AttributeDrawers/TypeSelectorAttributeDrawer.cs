using UnityEngine.UIElements;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    // BUGS:
    // 1. Open UI Builder overview, after select Type Selector, maybe the first draw is not working
    // 2. Create SubObject type D, sometimes the dropdown of the SubObject will not show, you can change to C and D again. Maybe is necessary to retry a few times to show D
    // Note that when this happens, the child object is drawn as a PropertyField instead of a TypeSelector.
    // Part of the problem is inside of AttributeApplier.ProcessAttributes -> WaitForGeometryInitialization
    public class TypeSelectorAttributeDrawer : Z3AttributeDrawer<TypeSelectorAttribute>
    {
        protected override void Draw()
        {
            // TODO: First time when you open inspector is opening a array, but the Member Info is correct. Review AttributeApplier
            if (SerializedProperty.propertyPath.EndsWith("]"))
                return;

            TypeSelector typeSelector = new(SerializedProperty);

            int index = VisualElement.parent.IndexOf(VisualElement);
            VisualElement.parent.Insert(index, typeSelector);
            VisualElement.style.display = DisplayStyle.None; // The TypeSelector draws the label and the fields
        }
    }
}
