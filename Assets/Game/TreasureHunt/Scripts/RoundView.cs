using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.TreasureHunt
{
    /// <summary>Shows the chests of one round and reports which one was clicked. Contains no rules.</summary>
    public sealed class RoundView : MonoBehaviour
    {
        [SerializeField] private ChestView _chestPrefab;
        [SerializeField] private RectTransform _chestRoot;

        private readonly List<ChestView> _chests = new List<ChestView>();

        /// <summary>Raised with the index of the clicked chest.</summary>
        public event Action<int> ChestClicked;

        public IReadOnlyList<ChestView> Chests => _chests;

        /// <summary>Replaces any chests from the previous round with new, closed ones.</summary>
        public void ShowRound(int chestCount)
        {
            foreach (ChestView chest in _chests)
            {
                Destroy(chest.gameObject);
            }

            _chests.Clear();

            for (int i = 0; i < chestCount; i++)
            {
                int chestIndex = i;
                ChestView chest = Instantiate(_chestPrefab, _chestRoot);
                chest.Clicked += () => ChestClicked?.Invoke(chestIndex);
                chest.ShowClosed();
                _chests.Add(chest);
            }
        }
    }
}
