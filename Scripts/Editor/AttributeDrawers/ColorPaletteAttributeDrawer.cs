using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Z3.UIBuilder.Core;
using Z3.Utils.ExtensionMethods;

namespace Z3.UIBuilder.Editor
{
    public class ColorPaletteAttributeDrawer : Z3AttributeDrawer<ColorPaletteAttribute>
    {
        protected override bool CanDraw() => MemberInfo.IsAssignableFrom(typeof(Color));

        protected override void Draw()
        {
            ColorField colorField = VisualElement.Q<ColorField>();
            if (colorField == null)
                return;

            ColorPalette palette = new();
            palette.BindField(colorField);
            colorField.parent.Insert(colorField.parent.IndexOf(colorField) + 1, palette);
        }
    }
}
