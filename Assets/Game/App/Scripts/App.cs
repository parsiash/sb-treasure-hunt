using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Core;
using Game.Economy;
using Game.Rewards;
using Game.TreasureHunt;
using UnityEngine;
using ILogger = Game.Core.ILogger;

namespace Game.App
{
    /// <summary>The composition root: creates everything the game needs, connects it, and cleans it up.</summary>
    public sealed class App : MonoBehaviour
    {
        [SerializeField] private RectTransform uiRoot;
        [SerializeField] private LoadScreen loadScreen;
        [SerializeField] private WalletHudView walletHudViewPrefab;
        [SerializeField] private ResourceIcons resourceIcons;
        [SerializeField] private TreasureHuntMinigameView minigameViewPrefab;

        private WalletHudView _walletHudView;
        private WalletHudController _walletHudController;
        private TreasureHuntMinigameView _minigameView;
        private TreasureHuntController _treasureHuntController;

        private void Start()
        {
            loadScreen.RestartClicked += Load;
            Load();
        }

        private void OnDestroy()
        {
            Unload();
        }

        private void Load()
        {
            // Destroying App cancels a load in progress.
            LoadAsync(destroyCancellationToken).Forget();
        }

        /// <summary>Loads the game behind the load screen. If anything fails, removes what was built and offers a restart.</summary>
        private async UniTaskVoid LoadAsync(CancellationToken cancellationToken)
        {
            var logger = new UnityLogger();
            loadScreen.ShowLoading();
            try
            {
                await LoadGameAsync(logger, cancellationToken);
                loadScreen.Hide();
            }
            // Checks our own token, so only destroying App ends a load silently. A timeout, for example, is still a failure.
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                // The whole exception, since an unexpected one can't be traced from its message alone.
                logger.Error($"Loading failed: {exception}");
                Unload();
                loadScreen.ShowError();
            }
        }

        /// <summary>Loads the configs, then builds the game from them. Throws if any step fails.</summary>
        private async UniTask LoadGameAsync(ILogger logger, CancellationToken cancellationToken)
        {
            // Core services
            var time = new SystemTime();
            var configService = new ResourcesConfigService();

            // Configs, which the systems need
            (ResourceCatalog resourceCatalog, TreasureHuntConfig treasureHuntConfig) = await UniTask.WhenAll(
                configService.LoadAsync<ResourceCatalog>(cancellationToken),
                configService.LoadAsync<TreasureHuntConfig>(cancellationToken));
            ValidateConfigs(resourceCatalog, treasureHuntConfig);

            // Core systems
            var walletSystem = new WalletSystem(resourceCatalog);
            var rewardSystem = new RewardSystem(walletSystem);
            var treasureHuntSystem = new TreasureHuntSystem(treasureHuntConfig);

            // Wallet HUD
            _walletHudView = Instantiate(walletHudViewPrefab, uiRoot);
            _walletHudController = new WalletHudController(walletSystem, resourceCatalog, resourceIcons, _walletHudView);

            // Treasure hunt minigame
            _minigameView = Instantiate(minigameViewPrefab, uiRoot);
            _treasureHuntController = new TreasureHuntController(
                treasureHuntSystem,
                treasureHuntConfig,
                rewardSystem,
                _minigameView,
                time,
                logger);
        }

        /// <summary>Removes everything a load built, even if it only got partway, so the next one starts clean.</summary>
        private void Unload()
        {
            _treasureHuntController?.Dispose();
            _treasureHuntController = null;
            _walletHudController?.Dispose();
            _walletHudController = null;

            if (_minigameView != null)
            {
                Destroy(_minigameView.gameObject);
            }

            if (_walletHudView != null)
            {
                Destroy(_walletHudView.gameObject);
            }
        }

        /// <summary>Checks the rules that need more than one config. Each config checks its own values when created.</summary>
        private static void ValidateConfigs(ResourceCatalog resourceCatalog, TreasureHuntConfig treasureHuntConfig)
        {
            treasureHuntConfig.RewardTable.EnsureResourcesExist(resourceCatalog);
        }
    }
}
