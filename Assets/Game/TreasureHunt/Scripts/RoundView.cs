using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.TreasureHunt
{
    /// <summary>Shows the chests and attempts of one round, and reports which one was clicked. Contains no rules.</summary>
    public sealed class RoundView : MonoBehaviour
    {
        [SerializeField] private ChestView chestPrefab;
        [SerializeField] private RectTransform chestRoot;
        [SerializeField] private ScrollRect chestScroll;
        [SerializeField] private TMP_Text attemptsText;
        [SerializeField] private string attemptsFormat;

        private readonly List<ChestView> _chests = new List<ChestView>();

        /// <summary>Raised with the index of the clicked chest.</summary>
        public event Action<int> ChestClicked;

        public IReadOnlyList<ChestView> Chests => _chests;

        /// <summary>Replaces any chests from the previous round with new, closed ones.</summary>
        public void ShowRound(int chestCount)
        {
            ClearChests();

            for (int i = 0; i < chestCount; i++)
            {
                _chests.Add(CreateChest(i));
            }

            ScrollToTop();
        }

        public void ShowAttempts(int attemptsLeft, int attemptCount)
        {
            attemptsText.text = string.Format(attemptsFormat, attemptsLeft, attemptCount);
        }

        private void ClearChests()
        {
            foreach (ChestView chest in _chests)
            {
                // Destroy waits until the end of the frame, so an old chest could still report a click.
                chest.Clicked -= OnChestClicked;
                Destroy(chest.gameObject);
            }

            _chests.Clear();
        }

        private void ScrollToTop()
        {
            chestScroll.StopMovement();
            chestRoot.anchoredPosition = Vector2.zero;
        }

        private ChestView CreateChest(int index)
        {
            ChestView chest = Instantiate(chestPrefab, chestRoot);
            chest.Initialize(index);
            chest.Clicked += OnChestClicked;
            chest.ShowStatus(ChestViewStatus.Closed);
            return chest;
        }

        private void OnChestClicked(int chestIndex)
        {
            ChestClicked?.Invoke(chestIndex);
        }
    }
}
