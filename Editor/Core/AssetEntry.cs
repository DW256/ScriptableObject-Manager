using System;
using UnityEngine;

namespace DW256.ScriptableObjectManager.Core
{
    public sealed class AssetEntry
    {
        public string Guid { get; }
        public string AssetPath { get; }
        public Type AssetType { get; }
        public ScriptableObject Instance { get; }

        public AssetEntry(string guid, string assetPath, ScriptableObject instance)
        {
            Guid = guid;
            AssetPath = assetPath;
            Instance = instance;
            AssetType = instance.GetType();
        }
    }
}