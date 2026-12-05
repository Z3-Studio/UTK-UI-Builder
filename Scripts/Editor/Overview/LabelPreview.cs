using System;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="LabelAttributeDrawer"/>
    /// </summary>
    public class LabelPreview
    {
        [Label("Custom Text")]
        public float field;

        [Label(LabelAttribute.MemberPrefix + nameof(Clock))]
        public int dynamicText;

        [Label("Custom Class Text")]
        public LabelExample classField;

        private string Clock => DateTime.Now.ToString("HH:mm:ss");
    }

    [Serializable]
    public class LabelExample
    {
        public string text;
    }
}
