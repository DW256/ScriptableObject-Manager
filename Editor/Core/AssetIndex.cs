using System;
using System.Collections.Generic;
using System.Linq;

namespace DW256.ScriptableObjectManager.Core
{
    public sealed class AssetIndex
    {
        private readonly List<AssetEntry> _all;
        private readonly Dictionary<string, AssetEntry> _byGuid;
        private readonly Dictionary<Type, List<AssetEntry>> _byType;

        public IReadOnlyList<AssetEntry> All => _all;
        public IEnumerable<Type> Types => _byType.Keys;

        internal AssetIndex(IEnumerable<AssetEntry> entries)
        {
            _all = new List<AssetEntry>(entries);
            _byGuid = new Dictionary<string, AssetEntry>(_all.Count);
            _byType = new Dictionary<Type, List<AssetEntry>>();

            foreach (var entry in _all)
            {
                _byGuid[entry.Guid] = entry;

                if (!_byType.TryGetValue(entry.AssetType, out var list))
                {
                    list = new List<AssetEntry>();
                    _byType.Add(entry.AssetType, list);
                }

                list.Add(entry);
            }
        }

        public IReadOnlyList<AssetEntry> GetByType(Type type)
        {
            return _byType.TryGetValue(type, out var list)
                ? list
                : Array.Empty<AssetEntry>();
        }

        public AssetEntry GetByGuid(string guid)
        {
            _byGuid.TryGetValue(guid, out var entry);
            return entry;
        }
    }
}
