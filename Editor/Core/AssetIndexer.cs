using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace DW256.ScriptableObjectManager.Core
{
    public static class AssetIndexer
    {
        public static AssetIndex BuildIndex()
        {
            var guids = AssetDatabase.FindAssets("t:ScriptableObject");
            var entries = new List<AssetEntry>(guids.Length);

            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (string.IsNullOrEmpty(path))
                    continue;

                var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
                if (asset == null)
                    continue;

                entries.Add(new AssetEntry(guid, path, asset));
            }

            return new AssetIndex(entries);
        }
    }
}
