using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="ProgressBarAttributeDrawer"/>
    /// </summary>
    public class ProgressBarPreview
    {
        [ProgressBar(0f, 100f)]
        public float health = 60f;

        [ProgressBar(0f, 10f)]
        public int ammo = 4;
    }
}
