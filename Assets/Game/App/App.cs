using System;
using Game.Core;
using Game.Economy;
using Game.Rewards;
using Game.TreasureHunt;
using UnityEngine;

namespace Game.App
{
    /// <summary>The composition root: creates everything the game needs, connects it, and cleans it up.</summary>
    public sealed class App : MonoBehaviour
    {
        [SerializeField] private RectTransform _uiRoot;
        [SerializeField] private TreasureHuntMinigameView _minigameViewPrefab;
        [SerializeField] private WalletHudView _walletHudViewPrefab;

        private TreasureHuntController _treasureHuntController;
        private WalletHudController _walletHudController;

        private void Start()
        {
            var logger = new UnityLogger();
            TreasureHuntMinigameView minigameView = Instantiate(_minigameViewPrefab, _uiRoot);

            ResourceCatalog catalog;
            TreasureHuntConfig config;
            try
            {
                catalog = CreateResourceCatalog();
                config = CreateTreasureHuntConfig();
                config.RewardTable.EnsureResourcesExist(catalog);
            }
            catch (ArgumentException exception)
            {
                logger.Error($"Invalid config: {exception.Message}");
                minigameView.ShowInvalidConfig();
                return;
            }

            var time = new SystemTime();
            var walletSystem = new WalletSystem(catalog);
            var rewardSystem = new RewardSystem(walletSystem);
            var treasureHuntSystem = new TreasureHuntSystem(config);

            WalletHudView walletHudView = Instantiate(_walletHudViewPrefab, _uiRoot);
            _walletHudController = new WalletHudController(walletSystem, catalog, walletHudView);
            _treasureHuntController = new TreasureHuntController(
                treasureHuntSystem,
                config,
                rewardSystem,
                minigameView,
                time,
                logger);
        }

        private void OnDestroy()
        {
            _treasureHuntController?.Dispose();
            _walletHudController?.Dispose();
        }

        // Temporary: will come from a config asset through the config service.
        private static ResourceCatalog CreateResourceCatalog()
        {
            return new ResourceCatalog(new[]
            {
                new ResourceDefinition("coins", "Coins"),
                new ResourceDefinition("gems", "Gems")
            });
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
