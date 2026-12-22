using UnityEngine;

namespace Game.Economy
{
    /// <summary>The strip that holds the resource counters. Contains no rules.</summary>
    public sealed class WalletHudView : MonoBehaviour
    {
        [SerializeField] private ResourceCounterView _counterPrefab;
        [SerializeField] private RectTransform _counterRoot;

        /// <summary>Adds a counter after the existing ones. The caller sets its amount.</summary>
        public ResourceCounterView AddCounter(string displayName)
        {
            ResourceCounterView counter = Instantiate(_counterPrefab, _counterRoot);
            counter.Initialize(displayName);
            return counter;
        }
    }
}
