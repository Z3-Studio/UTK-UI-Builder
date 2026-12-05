using UnityEngine;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="SceneObjectOnlyAttributeDrawer"/>
    /// </summary>
    public class SceneObjectOnlyPreview
    {
        [SceneObjectOnly]
        public GameObject sceneObject;
    }
}
