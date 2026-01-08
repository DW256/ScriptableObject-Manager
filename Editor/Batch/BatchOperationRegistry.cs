using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace DW256.ScriptableObjectManager.Batch
{
    internal static class BatchOperationRegistry
    {
        private static IReadOnlyList<IBatchOperation> _cached;

        public static IReadOnlyList<IBatchOperation> Operations
        {
            get
            {
                if (_cached == null)
                    _cached = BuildCache();

                return _cached;
            }
        }

        private static IReadOnlyList<IBatchOperation> BuildCache()
        {
            return TypeCache.GetTypesDerivedFrom<IBatchOperation>()
                .Where(t => !t.IsAbstract && !t.IsInterface)
                .Select(t =>
                {
                    try
                    {
                        return (IBatchOperation)Activator.CreateInstance(t);
                    }
                    catch
                    {
                        return null;
                    }
                })
                .Where(o => o != null)
                .ToList();
        }

        public static void Invalidate()
        {
            _cached = null;
        }
    }
}
