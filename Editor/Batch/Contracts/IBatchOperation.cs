using System.Collections.Generic;
using DW256.ScriptableObjectManager.Core;

namespace DW256.ScriptableObjectManager.Batch
{
    internal interface IBatchOperation
    {
        string Name { get; }
        string Description { get; }

        bool CanExecute(IReadOnlyCollection<AssetEntry> targets);
        void Execute(IReadOnlyCollection<AssetEntry> targets);
    }
}
