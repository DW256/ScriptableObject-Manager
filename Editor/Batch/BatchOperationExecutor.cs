using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using DW256.ScriptableObjectManager.Core;

namespace DW256.ScriptableObjectManager.Batch
{
    internal static class BatchOperationExecutor
    {
        public static void Execute(
            IBatchOperation operation,
            IReadOnlyCollection<AssetEntry> targets)
        {
            if (operation == null || targets == null || targets.Count == 0)
                return;

            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName($"Batch: {operation.Name}");

            try
            {
                operation.Execute(targets);

                foreach (var entry in targets)
                {
                    if (entry?.Instance != null)
                        EditorUtility.SetDirty(entry.Instance);
                }

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
            finally
            {
                Undo.CollapseUndoOperations(undoGroup);
            }
        }
    }
}
