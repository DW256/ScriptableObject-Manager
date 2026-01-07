using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using DW256.ScriptableObjectManager.Core;

namespace DW256.ScriptableObjectManager.Reflection
{
    public static class DependencyGraphBuilder
    {
        public static DependencyGraph Build(AssetIndex index)
        {
            var referencesOut = new Dictionary<AssetEntry, List<AssetEntry>>();
            var referencesIn = new Dictionary<AssetEntry, List<AssetEntry>>();

            foreach (var entry in index.All)
            {
                var so = new SerializedObject(entry.Instance);
                var found = new HashSet<AssetEntry>();

                foreach (var obj in SerializedObjectInspector.EnumerateObjectReferences(so))
                {
                    if (obj is not ScriptableObject referencedSo)
                        continue;

                    var path = AssetDatabase.GetAssetPath(referencedSo);
                    if (string.IsNullOrEmpty(path))
                        continue;

                    var guid = AssetDatabase.AssetPathToGUID(path);
                    var referencedEntry = index.GetByGuid(guid);

                    if (referencedEntry == null || referencedEntry == entry)
                        continue;

                    found.Add(referencedEntry);
                }

                if (found.Count == 0)
                    continue;

                var outList = new List<AssetEntry>(found);
                referencesOut[entry] = outList;

                foreach (var target in outList)
                {
                    if (!referencesIn.TryGetValue(target, out var inList))
                    {
                        inList = new List<AssetEntry>();
                        referencesIn[target] = inList;
                    }

                    inList.Add(entry);
                }
            }

            return new DependencyGraph(referencesOut, referencesIn);
        }
    }
}
