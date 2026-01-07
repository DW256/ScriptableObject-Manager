using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using DW256.ScriptableObjectManager.Core;
using DW256.ScriptableObjectManager.Reflection;
using DW256.ScriptableObjectManager.Validation;

namespace DW256.ScriptableObjectManager.UI
{
    public sealed class ScriptableObjectManagerWindow : EditorWindow
    {
        private AssetIndex _index;
        private DependencyGraph _dependencyGraph;

        private ValidationRulesView _validationRulesView;
        private ValidationView _validationView;
        private List<ValidationResult> _validationResults;

        private System.Type _selectedType;
        private AssetEntry _selectedEntry;

        private string _search;

        [MenuItem("Tools/ScriptableObject Manager")]
        public static void Open()
        {
            GetWindow<ScriptableObjectManagerWindow>("SO Manager");
        }

        private void OnEnable()
        {
            _validationRulesView = new ValidationRulesView();
            _validationView = new ValidationView();
            Rebuild();
        }

        private void Rebuild()
        {
            _index = AssetIndexer.BuildIndex();
            _dependencyGraph = DependencyGraphBuilder.Build(_index);

            var context = new ValidationContext(_index);
            _validationResults = new List<ValidationResult>(
                ValidationRunner.RunAll(context));

            _selectedType = null;
            _selectedEntry = null;
        }

        private void OnGUI()
        {
            DrawToolbar();

            _validationRulesView.Draw();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginHorizontal();

            TypeListView.Draw(_index, ref _selectedType, ref _selectedEntry);
            AssetListView.Draw(_index, _selectedType, ref _selectedEntry, _search);

            EditorGUILayout.EndHorizontal();

            InspectorView.Draw(_selectedEntry);
            DependencyView.Draw(_selectedEntry, _dependencyGraph);
            _validationView.Draw(_validationResults, ref _selectedEntry);
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            if (GUILayout.Button("Refresh", EditorStyles.toolbarButton))
            {
                Rebuild();
            }

            GUILayout.FlexibleSpace();
            _search = GUILayout.TextField(_search, EditorStyles.toolbarSearchField);

            EditorGUILayout.EndHorizontal();
        }
    }
}
