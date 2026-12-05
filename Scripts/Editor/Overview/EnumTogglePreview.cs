using System;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="EnumToggleAttributeDrawer"/>
    /// </summary>
    public class EnumTogglePreview
    {
        public enum Direction { Left, Right, Up, Down }

        [Flags]
        public enum Element { None = 0, Fire = 1, Water = 2, Earth = 4, Air = 8 }

        [EnumToggle]
        public Direction direction;

        [EnumToggle]
        public Element elements;
    }
}
