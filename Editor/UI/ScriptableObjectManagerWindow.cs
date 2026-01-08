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
        private BatchOperationsView _batchOperationsView;

        private List<ValidationResult> _validationResults;

        private System.Type _selectedType;
        private AssetEntry _activeEntry;
        private readonly HashSet<AssetEntry> _selectedEntries = new();

        private string _search;

        // --- Search GUI styles (IMGUI-only) ---
        private bool _stylesCached;
        private GUIStyle _searchFieldStyle;
        private GUIStyle _searchCancelStyle;
        private GUIStyle _searchCancelEmptyStyle;

        internal IReadOnlyCollection<AssetEntry> SelectedEntries => _selectedEntries;
        internal AssetEntry ActiveEntry => _activeEntry;

        [MenuItem("Tools/ScriptableObject Manager")]
        public static void Open()
        {
            GetWindow<ScriptableObjectManagerWindow>("SO Manager");
        }

        private void OnEnable()
        {
            _validationRulesView = new ValidationRulesView();
            _validationView = new ValidationView();
            _batchOperationsView = new BatchOperationsView();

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
            _selectedEntries.Clear();
            _activeEntry = null;
        }

        private void OnGUI()
        {
            EnsureStylesCached();
            DrawToolbar();

            _validationRulesView.Draw();
            EditorGUILayout.Space(6);

            EditorGUILayout.BeginHorizontal();

            // LEFT PANEL
            EditorGUILayout.BeginVertical(GUILayout.Width(520));
            EditorGUILayout.BeginHorizontal();
            TypeListView.Draw(_index, ref _selectedType, this);
            AssetListView.Draw(_index, _selectedType, this, _search);
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();

            // RIGHT PANEL
            EditorGUILayout.BeginVertical();
            InspectorView.Draw(_activeEntry);
            DependencyView.Draw(_activeEntry, _dependencyGraph);

            EditorGUILayout.Space(6);
            _validationView.Draw(_validationResults, ref _activeEntry);

            EditorGUILayout.Space(6);
            _batchOperationsView.Draw(_selectedEntries);
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            if (GUILayout.Button("Refresh", EditorStyles.toolbarButton))
            {
                Rebuild();
            }

            GUILayout.FlexibleSpace();

            _search = GUILayout.TextField(
                _search,
                _searchFieldStyle,
                GUILayout.Width(200));

            if (GUILayout.Button(
                string.IsNullOrEmpty(_search) ? GUIContent.none : GUIContent.none,
                string.IsNullOrEmpty(_search)
                    ? _searchCancelEmptyStyle
                    : _searchCancelStyle))
            {
                _search = string.Empty;
                GUI.FocusControl(null);
            }

            EditorGUILayout.EndHorizontal();
        }

        private void EnsureStylesCached()
        {
            if (_stylesCached)
                return;

            _searchFieldStyle = GUI.skin.FindStyle("ToolbarSearchTextField");
            _searchCancelStyle = GUI.skin.FindStyle("ToolbarSearchCancelButton");
            _searchCancelEmptyStyle = GUI.skin.FindStyle("ToolbarSearchCancelButtonEmpty");

            _stylesCached = true;
        }

        internal void SelectEntry(AssetEntry entry)
        {
            var evt = Event.current;

            if (evt != null && (evt.control || evt.command))
            {
                if (_selectedEntries.Contains(entry))
                    _selectedEntries.Remove(entry);
                else
                    _selectedEntries.Add(entry);

                _activeEntry = entry;
            }
            else
            {
                _selectedEntries.Clear();
                _selectedEntries.Add(entry);
                _activeEntry = entry;
            }
        }

        internal void ClearSelection()
        {
            _selectedEntries.Clear();
            _activeEntry = null;
        }
    }
}
