using UnityEngine;

namespace Game.Core
{
    /// <summary>An asset for editing a config in the Inspector. The game only uses the plain class it creates.</summary>
    public abstract class ConfigAsset<T> : ScriptableObject where T : class
    {
        /// <summary>Creates the plain config. Throws if the values are invalid, since its constructor checks them.</summary>
        public abstract T ToConfig();
    }
}
