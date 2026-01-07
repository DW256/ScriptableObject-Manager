using DW256.ScriptableObjectManager.Core;

namespace DW256.ScriptableObjectManager.Validation
{
    public sealed class ValidationContext
    {
        public AssetIndex Index { get; }

        public ValidationContext(AssetIndex index)
        {
            Index = index;
        }
    }
}
