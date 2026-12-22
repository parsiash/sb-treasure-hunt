using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.TreasureHunt
{
    /// <summary>The minigame screen: Start button, status and the current round. Contains no rules.</summary>
    public sealed class TreasureHuntMinigameView : MonoBehaviour
    {
        [SerializeField] private Button _startButton;
        [SerializeField] private TMP_Text _statusText;
        [SerializeField] private RoundView _roundView;

        [Header("Texts")]
        [SerializeField] private string _readyStatus;
        [SerializeField] private string _playingStatus;
        [SerializeField] private string _wonStatus;
        [SerializeField] private string _lostStatus;
        [SerializeField] private string _invalidConfigStatus;

        public event Action StartClicked;

        public RoundView Round => _roundView;

        private void Awake()
        {
            _startButton.onClick.AddListener(() => StartClicked?.Invoke());
        }

        public void SetStartVisible(bool isVisible)
        {
            _startButton.gameObject.SetActive(isVisible);
        }

        public void ShowReady()
        {
            _statusText.text = _readyStatus;
        }

        public void ShowPlaying()
        {
            _statusText.text = _playingStatus;
        }

        public void ShowWon()
        {
            _statusText.text = _wonStatus;
        }

        public void ShowLost()
        {
            _statusText.text = _lostStatus;
        }

        public void ShowInvalidConfig()
        {
            _statusText.text = _invalidConfigStatus;
        }
    }
}
