using UnityEngine;

namespace Game.Economy
{
    /// <summary>The strip that holds the resource counters. Contains no rules.</summary>
    public sealed class WalletHudView : MonoBehaviour
    {
        [SerializeField] private ResourceCounterView counterPrefab;
        [SerializeField] private RectTransform counterRoot;

        /// <summary>Adds a counter after the existing ones. The caller sets its amount.</summary>
        public ResourceCounterView AddCounter(string displayName, Sprite icon)
        {
            ResourceCounterView counter = Instantiate(counterPrefab, counterRoot);
            counter.Initialize(displayName, icon);
            return counter;
        }
    }
}
