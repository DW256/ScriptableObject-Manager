using UnityEngine;
using DW256.ScriptableObjectManager.Validation;

namespace DW256.ScriptableObjectManager.Tests
{
    [CreateAssetMenu(menuName = "SO Manager Test/Item")]
    public sealed class TestItemSO : ScriptableObject
    {
        [Required]
        public string Id;

        [Required]
        public Sprite Icon;

        public int Value;
    }
}
