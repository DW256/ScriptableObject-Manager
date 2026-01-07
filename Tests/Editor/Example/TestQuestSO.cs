using System.Collections.Generic;
using UnityEngine;
using DW256.ScriptableObjectManager.Validation;

namespace DW256.ScriptableObjectManager.Tests
{
    [CreateAssetMenu(menuName = "SO Manager Test/Quest")]
    public sealed class TestQuestSO : ScriptableObject
    {
        [Required]
        public string QuestId;

        [TextArea]
        public string Description;

        [Required]
        public List<TestRewardSO> Rewards;

        public TestQuestSO NextQuest;
    }
}
