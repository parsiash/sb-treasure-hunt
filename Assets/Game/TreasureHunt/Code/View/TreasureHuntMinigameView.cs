using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.TreasureHunt
{
    /// <summary>The minigame screen: Start button, status and the current round. Contains no rules.</summary>
    public sealed class TreasureHuntMinigameView : MonoBehaviour, ITreasureHuntView
    {
        [SerializeField] private Button startButton;
        [SerializeField] private TMP_Text statusText;
        [SerializeField] private RoundView roundView;

        [Header("Texts")]
        [SerializeField] private string readyStatus;
        [SerializeField] private string playingStatus;
        [SerializeField] private string wonStatus;
        [SerializeField] private string lostStatus;

        public event Action StartClicked;
        public event Action<int> ChestClicked;

        private void Awake()
        {
            startButton.onClick.AddListener(() => StartClicked?.Invoke());
            roundView.ChestClicked += chestIndex => ChestClicked?.Invoke(chestIndex);
        }

        public void SetStartVisible(bool isVisible)
        {
            startButton.gameObject.SetActive(isVisible);
        }

        public void ShowStatus(TreasureHuntViewStatus status)
        {
            statusText.text = GetStatusText(status);
        }

        public void ShowRound(int chestCount)
        {
            roundView.ShowRound(chestCount);
        }

        public void ShowAttempts(int attemptsLeft, int attemptCount)
        {
            roundView.ShowAttempts(attemptsLeft, attemptCount);
        }

        public void ShowChestStatus(int chestIndex, ChestViewStatus status)
        {
            roundView.Chests[chestIndex].ShowStatus(status);
        }

        public void SetChestOpeningProgress(int chestIndex, float progress)
        {
            roundView.Chests[chestIndex].SetOpeningProgress(progress);
        }

        private string GetStatusText(TreasureHuntViewStatus status)
        {
            return status switch
            {
                TreasureHuntViewStatus.Ready => readyStatus,
                TreasureHuntViewStatus.Playing => playingStatus,
                TreasureHuntViewStatus.Won => wonStatus,
                TreasureHuntViewStatus.Lost => lostStatus,
                _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
            };
        }
    }
}
