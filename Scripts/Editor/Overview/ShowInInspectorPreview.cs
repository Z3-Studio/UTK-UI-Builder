using System;
using System.Collections.Generic;
using UnityEngine;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="ShowInInspectorAttributeProcessor"/>
    /// </summary>
    public class ShowInInspectorPreview
    {
        public string serializedField; // TODO: Remove this. Same as ButtonPreview: without a serialized field the processors don't run

        private int counter = 10;

        [ShowInInspector] private float nonSerializedField = 1.5f;
        [ShowInInspector] private readonly Vector3 readOnlyField = Vector3.one;

        [ShowInInspector] public int EditableProperty { get => counter; set => counter = value; }
        [ShowInInspector, ReadOnly] public int LockedProperty { get => counter; set => counter = value; }
        [ShowInInspector] public int ReadOnlyProperty => counter * 2;
        [ShowInInspector] public string LiveValue => DateTime.Now.ToString("HH:mm:ss");

        [ShowInInspector] public List<string> ReadOnlyList { get; } = new() { "A", "B", "C" };
        [ShowInInspector] public List<int> EditableList { get; set; } = new() { 1, 2, 3 };
        [ShowInInspector] public Dictionary<string, int> ReadOnlyCopy { get; } = new() { { "A", 1 }, { "B", 2 } };

        [ShowInInspector] public ShowInInspectorExample ClassInstance { get; set; } = new();
        [ShowInInspector] public object NullValue => null;
    }

    [Serializable]
    public class ShowInInspectorExample
    {
        public string stringField = "Text";
        public GameObject objectField;
    }
}
