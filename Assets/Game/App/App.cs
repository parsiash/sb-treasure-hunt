using System;
using System.Threading;
using Cysharp.Threading.Tasks;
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
            // Destroying App cancels a load in progress.
            StartAsync(destroyCancellationToken).Forget();
        }

        private async UniTaskVoid StartAsync(CancellationToken cancellationToken)
        {
            var logger = new UnityLogger();
            var configService = new ResourcesConfigService();
            // Created first, so the player sees its loading status, or that the config is invalid.
            TreasureHuntMinigameView minigameView = Instantiate(_minigameViewPrefab, _uiRoot);

            ResourceCatalog catalog;
            TreasureHuntConfig config;
            try
            {
                (catalog, config) = await UniTask.WhenAll(
                    configService.LoadAsync<ResourceCatalog>(cancellationToken),
                    configService.LoadAsync<TreasureHuntConfig>(cancellationToken));
                config.RewardTable.EnsureResourcesExist(catalog);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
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
    }
}
