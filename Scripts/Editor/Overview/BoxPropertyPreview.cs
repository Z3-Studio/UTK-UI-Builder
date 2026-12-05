using System;
using UnityEngine;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="BoxPropertyAttributeDrawer"/>
    /// </summary>
    public class BoxPropertyPreview
    {
        [BoxProperty]
        public GameObject field;

        [Title("Box in the field")]
        [BoxProperty]
        public BoxPropertyExample fieldExample;

        [Title("Box in the class")]
        public BoxPropertyClassExample classExample;
        public BoxPropertyClassExample otherClassExample;
    }

    [Serializable]
    public class BoxPropertyExample
    {
        public string stringField;
        public int intField;
    }

    [Serializable, BoxProperty]
    public class BoxPropertyClassExample
    {
        public string stringField;
        public GameObject objectField;
    }
}
