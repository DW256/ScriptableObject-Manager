using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using DW256.ScriptableObjectManager.Batch;
using DW256.ScriptableObjectManager.Core;

namespace DW256.ScriptableObjectManager.UI
{
    internal sealed class BatchOperationsView
    {
        private Vector2 _scroll;

        public void Draw(IReadOnlyCollection<AssetEntry> selectedEntries)
        {
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Batch Operations", EditorStyles.boldLabel);

            if (selectedEntries == null || selectedEntries.Count == 0)
            {
                EditorGUILayout.LabelField("Select multiple assets to enable batch operations.");
                return;
            }

            _scroll = EditorGUILayout.BeginScrollView(
                _scroll,
                GUILayout.Height(180));

            foreach (var op in BatchOperationRegistry.Operations)
            {
                DrawOperation(op, selectedEntries);
            }

            EditorGUILayout.EndScrollView();
        }

        private static void DrawOperation(
            IBatchOperation operation,
            IReadOnlyCollection<AssetEntry> targets)
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField(operation.Name, EditorStyles.boldLabel);
                EditorGUILayout.LabelField(operation.Description, EditorStyles.wordWrappedLabel);

                EditorGUILayout.Space(2);

                if (operation is IBatchOperationUI ui)
                {
                    ui.DrawUI();
                    EditorGUILayout.Space(2);
                }

                if (operation is IBatchOperationValidation validation)
                {
                    var msg = validation.GetValidationMessage(targets);
                    if (!string.IsNullOrEmpty(msg))
                        EditorGUILayout.HelpBox(msg, MessageType.Warning);
                }

                EditorGUI.BeginDisabledGroup(!operation.CanExecute(targets));

                if (GUILayout.Button("Execute"))
                {
                    if (operation is IQuickBatchOperation)
                    {
                        BatchOperationExecutor.Execute(operation, targets);
                        return;
                    }

                    var isDestructive =
                        operation is IDestructiveBatchOperation destructive &&
                        destructive.IsDestructive;

                    var message = isDestructive
                        ? $"This operation is destructive.\n\nExecute on {targets.Count} assets?"
                        : $"Execute batch operation on {targets.Count} assets?";

                    var executeLabel = isDestructive ? "Execute Anyway" : "Execute";

                    if (EditorUtility.DisplayDialog(
                        operation.Name,
                        message,
                        executeLabel,
                        "Cancel"))
                    {
                        BatchOperationExecutor.Execute(operation, targets);
                    }

                }

                EditorGUI.EndDisabledGroup();
            }
        }
    }
}
