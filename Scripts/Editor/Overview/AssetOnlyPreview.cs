using UnityEngine;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="AssetOnlyAttributeDrawer"/>
    /// </summary>
    public class AssetOnlyPreview
    {
        [AssetOnly]
        public GameObject prefab;
    }
}
