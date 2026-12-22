using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Game.Core
{
    /// <summary>Loads each config from the asset named after its class, in any <c>Resources/Configs</c> folder.</summary>
    public sealed class ResourcesConfigService : IConfigService
    {
        public async UniTask<T> LoadAsync<T>(CancellationToken cancellationToken) where T : class
        {
            string path = $"Configs/{typeof(T).Name}";
            var asset = await Resources.LoadAsync<ScriptableObject>(path).ToUniTask(cancellationToken: cancellationToken);

            if (asset is not ConfigAsset<T> configAsset)
            {
                string reason = asset == null ? "asset not found" : $"wrong asset type {asset.GetType().Name}";
                throw new ConfigLoadException($"{typeof(T).Name} at '{path}': {reason}.");
            }

            try
            {
                return configAsset.ToConfig();
            }
            catch (Exception exception)
            {
                throw new ConfigLoadException($"{typeof(T).Name} at '{path}': {exception.Message}", exception);
            }
        }
    }
}
