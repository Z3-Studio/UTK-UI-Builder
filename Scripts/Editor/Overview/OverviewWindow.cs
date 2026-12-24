using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Z3.UIBuilder.Core;
using Z3.UIBuilder.Editor.TreeViewer;
using Z3.UIBuilder.TreeViewer;
using Z3.Utils;
using Z3.Utils.ExtensionMethods;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Get all drawers and processors
    /// </summary>
    /// 
    /// Core members
    /// <seealso cref="EditorBuilder"/>
    /// <seealso cref="UIBuilderCache"/>
    /// <seealso cref="InspectorBuilder"/>
    /// <seealso cref="AttributeApplier"/>
    public class OverviewWindow : ObjectMenuWindow
    {
        private const string WindowName = "Overview";

        // Key: Preview type
        private readonly Dictionary<Type, string> summaries = new();

        [MenuItem(Z3Path.UiBuilderMenuPath + WindowName)]
        public static void OpenWindow()
        {
            GetWindow<OverviewWindow>(WindowName).Show();
        }

        protected override void BuildMenuTree(TreeMenu<object> tree)
        {
            const string AttributeDrawers = "Attribute Drawers";
            const string AttributeProcessors = "Attribute Processors";
            const string PropertyDrawers = "Property Drawers";

            // Attribute Drawers
            AddRoot(tree, AttributeDrawers, $"Attribute: {nameof(Z3VisualElementAttribute).ToBold()} Drawer: {nameof(Z3AttributeDrawer<Z3VisualElementAttribute>).ToBold()}");
            Add<TitlePreview>(tree, AttributeDrawers, "Draws a title above the field.");
            Add<BoxPropertyPreview>(tree, AttributeDrawers, "Draws the field inside a box. On a class declaration, every field of that type gets the box.");
            Add<MinMaxSliderPreview>(tree, AttributeDrawers, "Edits a Vector2 or Vector2Int as a range between two limits.");
            Add<TypeSelectorPreview>(tree, AttributeDrawers, "Picks the concrete type of a [SerializeReference] field or list.");
            Add<SliderPreview>(tree, AttributeDrawers, "Replaces an int or float field with a slider. Vectors use [VectorSlider].");
            Add<VectorSliderPreview>(tree, AttributeDrawers, "Replaces a vector with one slider per axis, one axis per line.");
            Add<ReadOnlyPreview>(tree, AttributeDrawers, "Shows the field disabled, so it can't be edited.");
            Add<PropertySettingsPreview>(tree, AttributeDrawers, "Sets how a nested class is drawn: with or without label, foldout and box.");
            Add<SceneReferencePreview>(tree, AttributeDrawers, "Picks a scene asset and stores its path in a string field.");
            Add<ShowIfPreview>(tree, AttributeDrawers, "Shows the field only while a member is true, isn't null or is equal to a value.");
            Add<HideIfPreview>(tree, AttributeDrawers, "Hides the field while a member is true, isn't null or is equal to a value.");
            Add<EnableIfPreview>(tree, AttributeDrawers, "Enables the field only while a member is true, isn't null or is equal to a value.");
            Add<DisableIfPreview>(tree, AttributeDrawers, "Disables the field while a member is true, isn't null or is equal to a value.");
            Add<ValueDropdownPreview>(tree, AttributeDrawers, "Picks the value from a collection returned by a field, property or method.");
            Add<LabelPreview>(tree, AttributeDrawers, "Replaces the label. With the $ prefix the text comes from a member and updates live.");
            Add<HideLabelPreview>(tree, AttributeDrawers, "Hides the label. On a class, shows its fields without the foldout.");
            Add<SuffixLabelPreview>(tree, AttributeDrawers, "Text after the input. Ex: a unit.");
            Add<PrefixLabelPreview>(tree, AttributeDrawers, "Text before the input. Ex: a currency.");
            Add<InlineButtonPreview>(tree, AttributeDrawers, "A button at the end of the field that calls a method.");
            Add<InlinePropertyPreview>(tree, AttributeDrawers, "Keeps the fields of a class always expanded. On a class declaration, every field of that type gets it.");
            Add<HideObjectPickerPreview>(tree, AttributeDrawers, "Hides the picker button of an object field.");
            Add<AssetOnlyPreview>(tree, AttributeDrawers, "The object field accepts only assets, not scene objects.");
            Add<SceneObjectOnlyPreview>(tree, AttributeDrawers, "The object field accepts only scene objects, not assets.");
            Add<OnValueChangedPreview>(tree, AttributeDrawers, "Calls a method when the field changes.");
            Add<EnumTogglePreview>(tree, AttributeDrawers, "Shows an enum as a row of buttons. With [Flags] many can be selected.");
            Add<ProgressBarPreview>(tree, AttributeDrawers, "Shows an int or float as a bar between two limits, changed by dragging.");
            Add<FolderPathPreview>(tree, AttributeDrawers, "A button beside a string field that picks a folder and stores its path.");
            Add<AssetPathPreview>(tree, AttributeDrawers, "Picks an asset and stores its path in a string field. The asset type can be restricted.");
            Add<ColorPalettePreview>(tree, AttributeDrawers, "Adds a color palette below the color field, bound to it.");

            // Attribute Processor
            AddRoot(tree, AttributeProcessors, $"Attribute: {nameof(Z3InspectorMemberAttribute).ToBold()} Drawer: {nameof(Z3InspectorMemberAttributeProcessor<Z3InspectorMemberAttribute>).ToBold()}");
            Add<OnInitInspectorPreview>(tree, AttributeProcessors, "Calls the method when the inspector is built.");
            Add<OnCloseInspectorPreview>(tree, AttributeProcessors, "Calls the method when the inspector is removed.");
            Add<ButtonPreview>(tree, AttributeProcessors, "Draws a button that calls the method.");
            Add<InfoBoxPreview>(tree, AttributeProcessors, "Draws a message box with the field. Types: Error, Warning, Info and None.");
            Add<ShowInInspectorPreview>(tree, AttributeProcessors, "Shows members that aren't serialized, like properties. With [ReadOnly] they can't be changed.");

            // Property Drawers
            AddRoot(tree, PropertyDrawers, $"Custom drawers for specific Properties. Drawer: {nameof(Z3PropertyDrawer<object>).ToBold()}");
            Add<InterfacePreview>(tree, PropertyDrawers, "Draws a SerializableInterface: an object field that accepts only objects that implement the interface.");

            const string Experimental = "Experimental";
            AddRoot(tree, Experimental, "Experiements to build new ideas");
            Add<PopupPreview>(tree, Experimental, "A popup to pick one item from a list.");
            Add<BreadcrumbPreview>(tree, Experimental, "A row of buttons with the path of steps. Clicking one goes back to it.");
            tree.Add(Experimental + "/Joystick", new JoystickPreview() { });

            tree.Add(Experimental + "/Table List", new TablePreview());
            tree.Add(Experimental + "/Progress Bar", new ProgressBar() { value = 60 });
            tree.Add(Experimental + "/Pie Chart", new PieChart() { value = 60 });
            tree.Add(Experimental + "/Radial Progress", new RadialProgress() { progress = 60 });
            tree.Add(Experimental + "/Drag Float Field", new DragFloatField("Drag Float Field") { value = 0.5f });
            tree.Add(Experimental + "/Color Picker Field", new ColorPickerField() { value = new(.2f, .4f, .6f, .8f)});

            // TODO: Use reflection to find all classes as: https://www.foundations.unity.com/components            
        }

        private void AddRoot(TreeMenu<object> tree, string path, string description)
        {
            tree.Add(path, new Label(description));
        }

        private void Add<T>(TreeMenu<object> tree, string path, string summary)
        {
            string className = typeof(T).Name;
            className = className.Replace("Preview", string.Empty);
            className = className.ToNiceString();

            path = $"{path}/{className}";

            T instance = Activator.CreateInstance<T>();
            tree.Add(path, instance);
            summaries[typeof(T)] = summary;
        }

        protected override VisualElement BuildContent(object target)
        {
            Type type = target.GetType();

            if (!summaries.TryGetValue(type, out string summary))
                return base.BuildContent(target);

            VisualElement content = new();
            content.Add(new HelpBox(summary, HelpBoxMessageType.Info));

            string implementation = GetImplementation(type);

            if (implementation != null)
            {
                Label implementationLabel = new(implementation);
                implementationLabel.style.color = Color.gray;
                implementationLabel.style.marginLeft = 4f;
                content.Add(implementationLabel);
            }

            VisualElement preview = base.BuildContent(target);
            preview.style.marginTop = 8f;
            content.Add(preview);

            content.Add(new SourceCodeView(type));
            return content;
        }

        // Ex: ShowIfPreview -> ShowIfAttribute -> ShowIfAttributeDrawer
        private static string GetImplementation(Type previewType)
        {
            string attributeName = previewType.Name.Replace("Preview", string.Empty);
            string attributeTypeName = attributeName + nameof(Attribute);

            foreach (KeyValuePair<Type, IZ3AttributeDrawer> drawer in UIBuilderCache.AttributeDrawers)
            {
                if (drawer.Key.Name == attributeTypeName)
                    return $"[{attributeName}]   Drawer: {drawer.Value.GetType().Name}   Phase: {drawer.Value.Phase}";
            }

            foreach (Z3InspectorMemberAttributeProcessor processor in UIBuilderCache.AttributeProcessor)
            {
                Type attributeType = ReflectionUtils.GetGenericArgumentFromBaseType(processor.GetType(), typeof(Z3InspectorMemberAttributeProcessor<>));

                if (attributeType?.Name == attributeTypeName)
                    return $"[{attributeName}]   Processor: {processor.GetType().Name}";
            }

            return null;
        }

        // -------------------------- EXPERIMENTS ------------------------


        /// <summary>
        /// PieChart https://docs.unity3d.com/Manual/UIE-pie-chart.html
        /// </summary>
        private class PieChart : VisualElement
        {
            float m_Radius = 100.0f;
            float m_Value = 40.0f;

            public float radius
            {
                get => m_Radius;
                set
                {
                    m_Radius = value;
                }
            }

            public float diameter => m_Radius * 2.0f;

            public float value
            {
                get { return m_Value; }
                set { m_Value = value; MarkDirtyRepaint(); }
            }

            public PieChart()
            {
                generateVisualContent += DrawCanvas;
            }

            void DrawCanvas(MeshGenerationContext ctx)
            {
                var painter = ctx.painter2D;
                painter.strokeColor = Color.white;
                painter.fillColor = Color.white;

                var percentage = m_Value;

                var percentages = new float[] { percentage, 100 - percentage };

                var colors = new Color32[] 
                {
                    Color.cyan,
                    Color.gray,
                };

                float angle = 0.0f;
                float anglePct = 0.0f;
                int k = 0;
                foreach (var pct in percentages)
                {
                    anglePct += 360.0f * (pct / 100);

                    painter.fillColor = colors[k++];
                    painter.BeginPath();
                    painter.MoveTo(new Vector2(m_Radius, m_Radius));
                    painter.Arc(new Vector2(m_Radius, m_Radius), m_Radius, angle, anglePct);
                    painter.Fill();

                    angle = anglePct;
                }
            }
        }
    }


    /// <summary>
    /// https://docs.unity3d.com/Manual/UIE-radial-progress.html
    /// https://docs.unity3d.com/Manual/UIE-radial-progress-use-vector-api.html
    /// </summary>
    [UxmlElement]
    public partial class RadialProgress : VisualElement
    {
        [UxmlAttribute]
        public float Progress { get; set; }

        // These are USS class names for the control overall and the label.
        public static readonly string ussClassName = "radial-progress";
        public static readonly string ussLabelClassName = "radial-progress__label";

        // These objects allow C# code to access custom USS properties.
        static CustomStyleProperty<Color> s_TrackColor = new CustomStyleProperty<Color>("--track-color");
        static CustomStyleProperty<Color> s_ProgressColor = new CustomStyleProperty<Color>("--progress-color");

        Color m_TrackColor = Color.gray;
        Color m_ProgressColor = Color.red;

        // This is the label that displays the percentage.
        Label m_Label;

        // This is the number that the Label displays as a percentage.
        float m_Progress;

        // A value between 0 and 100
        public float progress
        {
            // The progress property is exposed in C#.
            get => m_Progress;
            set
            {
                // Whenever the progress property changes, MarkDirtyRepaint() is named. This causes a call to the
                // generateVisualContents callback.
                m_Progress = value;
                m_Label.text = Mathf.Clamp(Mathf.Round(value), 0, 100) + "%";
                MarkDirtyRepaint();
            }
        }

        // This default constructor is RadialProgress's only constructor.
        public RadialProgress()
        {
            // Create a Label, add a USS class name, and add it to this visual tree.
            m_Label = new Label();
            m_Label.AddToClassList(ussLabelClassName);
            Add(m_Label);

            // Add the USS class name for the overall control.
            AddToClassList(ussClassName);

            // Register a callback after custom style resolution.
            RegisterCallback<CustomStyleResolvedEvent>(evt => CustomStylesResolved(evt));

            // Register a callback to generate the visual content of the control.
            generateVisualContent += GenerateVisualContent;

            style.left = 20;
            style.top = 20;
            style.width = 200;
            style.height = 200;
        }

        static void CustomStylesResolved(CustomStyleResolvedEvent evt)
        {
            RadialProgress element = (RadialProgress)evt.currentTarget;
            element.UpdateCustomStyles();
        }

        // After the custom colors are resolved, this method uses them to color the meshes and (if necessary) repaint
        // the control.
        void UpdateCustomStyles()
        {
            bool repaint = false;
            if (customStyle.TryGetValue(s_ProgressColor, out m_ProgressColor))
                repaint = true;

            if (customStyle.TryGetValue(s_TrackColor, out m_TrackColor))
                repaint = true;

            if (repaint)
                MarkDirtyRepaint();
        }

        void GenerateVisualContent(MeshGenerationContext context)
        {
            float width = contentRect.width;
            float height = contentRect.height;

            var painter = context.painter2D;
            painter.lineWidth = 10.0f;
            painter.lineCap = LineCap.Butt;

            // Draw the track
            painter.strokeColor = m_TrackColor;
            painter.BeginPath();
            painter.Arc(new Vector2(width * 0.5f, height * 0.5f), width * 0.5f, 0.0f, 360.0f);
            painter.Stroke();

            // Draw the progress
            painter.strokeColor = m_ProgressColor;
            painter.BeginPath();
            painter.Arc(new Vector2(width * 0.5f, height * 0.5f), width * 0.5f, -90.0f, 360.0f * (progress / 100.0f) - 90.0f);
            painter.Stroke();
        }
    }
}