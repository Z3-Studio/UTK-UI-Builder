using UnityEngine;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="AssetPathAttributeDrawer"/>
    /// </summary>
    public class AssetPathPreview
    {
        [AssetPath]
        public string anyAsset;

        [AssetPath(typeof(Texture2D))]
        public string texture;
    }
}
