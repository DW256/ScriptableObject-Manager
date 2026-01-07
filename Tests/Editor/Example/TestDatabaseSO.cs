using System.Collections.Generic;
using UnityEngine;
using DW256.ScriptableObjectManager.Validation;

namespace DW256.ScriptableObjectManager.Tests
{
    [CreateAssetMenu(menuName = "SO Manager Test/Database")]
    public sealed class TestDatabaseSO : ScriptableObject
    {
        [Required]
        public List<TestItemSO> Items;

        [Required]
        public List<TestQuestSO> Quests;
    }
}
