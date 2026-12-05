using System;
using System.Collections.Generic;
using UnityEngine;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="ShowPropertyAttributeProcessor"/>
    /// </summary>
    public class ShowPropertyPreview
    {
        public string serializedField; // TODO: Remove this. Same as ButtonPreview: without a serialized field the processors don't run

        private int counter = 10;

        [ShowProperty] private float nonSerializedField = 1.5f;
        [ShowProperty] private readonly Vector3 readOnlyField = Vector3.one;

        [ShowProperty] public int EditableProperty { get => counter; set => counter = value; }
        [ShowProperty] public int ReadOnlyProperty => counter * 2;
        [ShowProperty] public string LiveValue => DateTime.Now.ToString("HH:mm:ss");

        [ShowProperty] public List<string> ReadOnlyList { get; } = new() { "A", "B", "C" };
        [ShowProperty] public List<int> EditableList { get; set; } = new() { 1, 2, 3 };
        [ShowProperty] public Dictionary<string, int> ReadOnlyCopy { get; } = new() { { "A", 1 }, { "B", 2 } };

        [ShowProperty] public ShowPropertyExample ClassInstance { get; set; } = new();
        [ShowProperty] public object NullValue => null;
    }

    [Serializable]
    public class ShowPropertyExample
    {
        public string stringField = "Text";
        public GameObject objectField;
    }
}
