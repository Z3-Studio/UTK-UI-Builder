using System;
using Object = UnityEngine.Object;

namespace Z3.UIBuilder.Core
{
    /// <summary> Asset path in a string, chosen with an object field </summary>
    public sealed class AssetPathAttribute : Z3VisualElementAttribute
    {
        public Type AssetType { get; }

        public AssetPathAttribute(Type assetType = null) => AssetType = assetType ?? typeof(Object);
    }
}
