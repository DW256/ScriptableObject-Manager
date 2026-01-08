namespace DW256.ScriptableObjectManager.Batch
{
    internal interface IDestructiveBatchOperation
    {
        bool IsDestructive { get; }
    }
}