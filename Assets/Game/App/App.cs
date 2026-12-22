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
        [SerializeField] private GameObject _loadingIndicator;
        [SerializeField] private LoadErrorDialog _loadErrorDialogPrefab;
        [SerializeField] private TreasureHuntMinigameView _minigameViewPrefab;
        [SerializeField] private WalletHudView _walletHudViewPrefab;

        private TreasureHuntController _treasureHuntController;
        private WalletHudController _walletHudController;

        private void Start()
        {
            Load();
        }

        private void OnDestroy()
        {
            _treasureHuntController?.Dispose();
            _walletHudController?.Dispose();
        }

        private void Load()
        {
            // Destroying App cancels a load in progress.
            LoadAsync(destroyCancellationToken).Forget();
        }

        /// <summary>Loads the configs, then builds the game. If they can't be loaded, builds nothing and offers a restart.</summary>
        private async UniTaskVoid LoadAsync(CancellationToken cancellationToken)
        {
            // Core services
            var logger = new UnityLogger();
            var time = new SystemTime();
            var configService = new ResourcesConfigService();

            // Configs, which the systems need
            _loadingIndicator.SetActive(true);
            ResourceCatalog resourceCatalog;
            TreasureHuntConfig treasureHuntConfig;
            try
            {
                (resourceCatalog, treasureHuntConfig) = await UniTask.WhenAll(
                    configService.LoadAsync<ResourceCatalog>(cancellationToken),
                    configService.LoadAsync<TreasureHuntConfig>(cancellationToken));
                ValidateConfigs(resourceCatalog, treasureHuntConfig);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.Error($"Loading failed: {exception.Message}");
                _loadingIndicator.SetActive(false);
                ShowLoadError();
                return;
            }

            _loadingIndicator.SetActive(false);

            // Core systems
            var walletSystem = new WalletSystem(resourceCatalog);
            var rewardSystem = new RewardSystem(walletSystem);
            var treasureHuntSystem = new TreasureHuntSystem(treasureHuntConfig);

            // Wallet HUD
            WalletHudView walletHudView = Instantiate(_walletHudViewPrefab, _uiRoot);
            _walletHudController = new WalletHudController(walletSystem, resourceCatalog, walletHudView);

            // Treasure hunt minigame
            TreasureHuntMinigameView minigameView = Instantiate(_minigameViewPrefab, _uiRoot);
            _treasureHuntController = new TreasureHuntController(
                treasureHuntSystem,
                treasureHuntConfig,
                rewardSystem,
                minigameView,
                time,
                logger);
        }

        /// <summary>Checks the rules that need more than one config. Each config checks its own values when created.</summary>
        private static void ValidateConfigs(ResourceCatalog resourceCatalog, TreasureHuntConfig treasureHuntConfig)
        {
            treasureHuntConfig.RewardTable.EnsureResourcesExist(resourceCatalog);
        }

        private void ShowLoadError()
        {
            LoadErrorDialog dialog = Instantiate(_loadErrorDialogPrefab, _uiRoot);
            dialog.RestartClicked += () =>
            {
                Destroy(dialog.gameObject);
                Load();
            };
        }
    }
}
