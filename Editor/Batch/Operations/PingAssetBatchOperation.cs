using System.Collections.Generic;
using UnityEditor;
using DW256.ScriptableObjectManager.Core;

namespace DW256.ScriptableObjectManager.Batch
{
    internal sealed class PingAssetBatchOperation : IBatchOperation, IQuickBatchOperation
    {
        public string Name => "Ping Assets";
        public string Description => "Pings selected ScriptableObject assets in the Project window.";

        public bool CanExecute(IReadOnlyCollection<AssetEntry> targets)
        {
            return targets != null && targets.Count > 0;
        }

        public void Execute(IReadOnlyCollection<AssetEntry> targets)
        {
            foreach (var entry in targets)
            {
                if (entry?.Instance == null)
                    continue;

                EditorGUIUtility.PingObject(entry.Instance);
            }
        }
    }
}
