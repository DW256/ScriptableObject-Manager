using System.Collections.Generic;
using DW256.ScriptableObjectManager.Core;

namespace DW256.ScriptableObjectManager.Reflection
{
    public sealed class DependencyGraph
    {
        private readonly Dictionary<AssetEntry, List<AssetEntry>> _referencesOut;
        private readonly Dictionary<AssetEntry, List<AssetEntry>> _referencesIn;

        public DependencyGraph(
            Dictionary<AssetEntry, List<AssetEntry>> referencesOut,
            Dictionary<AssetEntry, List<AssetEntry>> referencesIn)
        {
            _referencesOut = referencesOut;
            _referencesIn = referencesIn;
        }

        public IReadOnlyList<AssetEntry> GetReferencesOut(AssetEntry entry)
        {
            return _referencesOut.TryGetValue(entry, out var list)
                ? list
                : System.Array.Empty<AssetEntry>();
        }

        public IReadOnlyList<AssetEntry> GetReferencesIn(AssetEntry entry)
        {
            return _referencesIn.TryGetValue(entry, out var list)
                ? list
                : System.Array.Empty<AssetEntry>();
        }
    }
}
