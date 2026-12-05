using UnityEngine.UIElements;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    public class BoxPropertyAttributeDrawer : Z3AttributeDrawer<BoxPropertyAttribute>
    {
        protected override DrawerPhase Phase => DrawerPhase.Wrapper;

        // Note: Hidden in the Visibility phase, an empty box would remain
        protected override bool CanDraw() => VisualElement.style.display.value != DisplayStyle.None;

        protected override void Draw()
        {
            BoxView box = new()
            {
                name = $"Box:{MemberInfo.Name}"
            };

            VisualElement parent = VisualElement.parent;
            parent.Insert(parent.IndexOf(VisualElement), box);
            box.Add(VisualElement);
        }
    }
}
