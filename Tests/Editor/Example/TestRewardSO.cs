using UnityEngine;
using DW256.ScriptableObjectManager.Validation;

namespace DW256.ScriptableObjectManager.Tests
{
    [CreateAssetMenu(menuName = "SO Manager Test/Reward")]
    public sealed class TestRewardSO : ScriptableObject
    {
        [Required]
        public TestItemSO Item;

        public int Amount;
    }
}
