using System;
using UnityEngine;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="InlinePropertyAttributeDrawer"/>
    /// </summary>
    public class InlinePropertyPreview
    {
        [InlineProperty]
        public InlinePropertyExample field;

        [Title("Inline in the class")]
        public InlinePropertyClassExample classExample;
    }

    [Serializable]
    public class InlinePropertyExample
    {
        public string text;
        public int number;
    }

    [Serializable, InlineProperty]
    public class InlinePropertyClassExample
    {
        public float value;
        public GameObject reference;
    }
}
