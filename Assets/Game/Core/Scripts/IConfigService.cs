using System.Threading;
using Cysharp.Threading.Tasks;

namespace Game.Core
{
    /// <summary>Loads configs as plain classes, so where they come from can be replaced.</summary>
    public interface IConfigService
    {
        /// <summary>Loads the config of type <typeparamref name="T"/>. Throws <see cref="ConfigLoadException"/> if it is missing or invalid.</summary>
        UniTask<T> LoadAsync<T>(CancellationToken cancellationToken) where T : class;
    }
}
