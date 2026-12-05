using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Z3.UIBuilder.Editor
{
    /// <summary> Object field that keeps the asset path in a string </summary>
    public class AssetPathView : ObjectField
    {
        public AssetPathView(SerializedProperty property, Type assetType) : base(property.displayName)
        {
            objectType = assetType;
            allowSceneObjects = false;
            AddToClassList(alignedFieldUssClassName);

            this.RegisterValueChangedCallback(evt =>
            {
                property.stringValue = evt.newValue != null ? AssetDatabase.GetAssetPath(evt.newValue) : string.Empty;
                property.serializedObject.ApplyModifiedProperties();
            });

            this.TrackPropertyValue(property, Read);
            Read(property);
        }

        private void Read(SerializedProperty property)
        {
            SetValueWithoutNotify(AssetDatabase.LoadAssetAtPath(property.stringValue, objectType));
            tooltip = property.stringValue;
        }
    }
}
