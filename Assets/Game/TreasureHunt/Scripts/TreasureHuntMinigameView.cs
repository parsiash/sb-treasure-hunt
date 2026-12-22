using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.TreasureHunt
{
    /// <summary>The minigame screen: Start button, status and the current round. Contains no rules.</summary>
    public sealed class TreasureHuntMinigameView : MonoBehaviour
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

        public RoundView Round => roundView;

        private void Awake()
        {
            startButton.onClick.AddListener(() => StartClicked?.Invoke());
        }

        public void SetStartVisible(bool isVisible)
        {
            startButton.gameObject.SetActive(isVisible);
        }

        public void ShowReady()
        {
            statusText.text = readyStatus;
        }

        public void ShowPlaying()
        {
            statusText.text = playingStatus;
        }

        public void ShowWon()
        {
            statusText.text = wonStatus;
        }

        public void ShowLost()
        {
            statusText.text = lostStatus;
        }
    }
}
