using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="SuffixLabelAttributeDrawer"/>
    /// </summary>
    public class SuffixLabelPreview
    {
        [SuffixLabel("m/s")]
        public float speed = 5f;

        [SuffixLabel("%")]
        public int chance = 50;
    }
}
