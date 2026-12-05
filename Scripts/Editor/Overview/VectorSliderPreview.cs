using UnityEngine;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="VectorSliderAttributeDrawer"/>
    /// </summary>
    public class VectorSliderPreview
    {
        [VectorSlider(0f, 10f)]
        public Vector3 vector;

        [VectorSlider(0f, 10f)]
        public Vector2Int vectorInt;
    }
}
