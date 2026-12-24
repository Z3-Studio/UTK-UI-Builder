using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEditor.UIElements;
using UnityEngine;
using Z3.UIBuilder.ExtensionMethods;
using Z3.Utils.ExtensionMethods;
using Object = UnityEngine.Object;

namespace Z3.UIBuilder.Editor
{
    [NoAutoStaticsCleanup]
    public class MonoScriptView : ObjectField
    {
        private static readonly Dictionary<Type, MonoScript> cache = new();

        public MonoScriptView(Object target, SerializedObject serializedObject) : this(target)
        {
            bindingPath = "m_Script";
            this.Bind(serializedObject);
        }

        public MonoScriptView(object target) : base("Script")
        {
            objectType = typeof(MonoScript);
            SetEnabled(false);
            this.AddAlignedStyle();

            if (target is ScriptableObject scriptableObject)
            {
                value = MonoScript.FromScriptableObject(scriptableObject);
            }
            else if (target is MonoBehaviour monoBehaviour)
            {
                value = MonoScript.FromMonoBehaviour(monoBehaviour);
            }
            else
            {
                // Inside a closed foldout, the search waits until it is opened
                Type type = target.GetType();
                this.WaitForGeometryInitialization(() => ShowScript(type));
            }
        }

        private void ShowScript(Type type)
        {
            if (!cache.TryGetValue(type, out MonoScript script))
            {
                script = FindScript(type);
                cache.Add(type, script);
            }

            SetValueWithoutNotify(script);

            if (script == null)
            {
                tooltip = $"Source file of {type.Name} not found, it may come from a compiled DLL";
            }
        }

        private static MonoScript FindScript(Type type)
        {
            // A nested type is in the file of the outer one
            while (type.IsNested)
            {
                type = type.DeclaringType;
            }

            string assemblyName = type.Assembly.GetName().Name;
            Assembly assembly = CompilationPipeline.GetAssemblies().FirstOrDefault(a => a.name == assemblyName);
            if (assembly == null)
                return null;

            string typeName = type.Name.Split('`')[0]; // Generic types: Name`1
            Regex declaration = new($@"^[^/*\r\n]*\b(class|struct)\s+{typeName}\b", RegexOptions.Multiline);

            // The file with the name of the type goes first, usually it is the only one read
            IEnumerable<string> paths = assembly.sourceFiles.OrderByDescending(p => Path.GetFileNameWithoutExtension(p) == typeName);

            foreach (string path in paths)
            {
                string physicalPath = FileUtil.GetPhysicalPath(path);
                if (!File.Exists(physicalPath)) // Moved or deleted, not compiled yet
                    continue;

                string code = File.ReadAllText(physicalPath);
                bool sameNamespace = type.Namespace == null || code.Contains(type.Namespace);

                if (sameNamespace && declaration.IsMatch(code))
                    return AssetDatabase.LoadAssetAtPath<MonoScript>(path);
            }

            return null;
        }
    }
}
