using System;
using Game.Core;
using Game.TreasureHunt;
using UnityEngine;

namespace Game.App
{
    /// <summary>The composition root: creates everything the game needs, connects it, and cleans it up.</summary>
    public sealed class App : MonoBehaviour
    {
        [SerializeField] private RectTransform _uiRoot;
        [SerializeField] private TreasureHuntMinigameView _minigameViewPrefab;

        private TreasureHuntController _treasureHuntController;

        private void Start()
        {
            TreasureHuntConfig config = CreateTreasureHuntConfig();
            TreasureHuntMinigameView view = Instantiate(_minigameViewPrefab, _uiRoot);
            _treasureHuntController = new TreasureHuntController(
                new TreasureHuntSystem(config),
                config,
                view,
                new SystemTime());
        }

        private void OnDestroy()
        {
            _treasureHuntController?.Dispose();
        }

        // Temporary: will come from a config asset through the config service.
        private static TreasureHuntConfig CreateTreasureHuntConfig()
        {
            return new TreasureHuntConfig(
                chestCount: 9,
                attemptCount: 3,
                openingDuration: TimeSpan.FromSeconds(2),
                rewardTable: new RewardTable(new[]
                {
                    new RewardTableEntry("coins", minAmount: 50, maxAmount: 150),
                    new RewardTableEntry("gems", minAmount: 5, maxAmount: 15)
                }));
        }
    }
}
