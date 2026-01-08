using System.Collections.Generic;

namespace DW256.ScriptableObjectManager.Batch
{
    internal interface IBatchOperationValidation
    {
        string GetValidationMessage(IReadOnlyCollection<Core.AssetEntry> targets);
    }
}
