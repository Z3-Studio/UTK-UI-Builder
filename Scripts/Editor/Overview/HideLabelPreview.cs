using System;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="HideLabelAttributeDrawer"/>
    /// </summary>
    public class HideLabelPreview
    {
        [HideLabel]
        public string field = "Field without label";

        [HideLabel]
        public HideLabelExample classField;
    }

    [Serializable]
    public class HideLabelExample
    {
        public string text;
        public int number;
    }
}
