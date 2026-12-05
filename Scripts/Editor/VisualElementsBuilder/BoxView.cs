using UnityEngine;
using UnityEngine.UIElements;
using Z3.Utils.ExtensionMethods;

namespace Z3.UIBuilder.Editor
{
    public class BoxView : VisualElement
    {
        // Note: Transparent to darken both themes
        private static readonly Color BoxColor = new(0f, 0f, 0f, 0.15f);

        public BoxView()
        {
            style.backgroundColor = BoxColor;
            style.SetBorderRadius(3f);
            style.SetPadding(4f);
            style.marginTop = 2f;
            style.marginBottom = 2f;
        }
    }
}
