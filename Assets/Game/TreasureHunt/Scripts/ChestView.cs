using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.TreasureHunt
{
    /// <summary>Shows one chest and reports clicks on it. Contains no rules.</summary>
    public sealed class ChestView : MonoBehaviour
    {
        [Serializable]
        private struct Look
        {
            public Color Color;
            public string Label;
        }

        [SerializeField] private Button _button;
        [SerializeField] private Image _background;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private GameObject _progressBar;
        [SerializeField] private Image _progressFill;

        [Header("Looks")]
        [SerializeField] private Look _closed;
        [SerializeField] private Look _opening;
        [SerializeField] private Look _openedEmpty;
        [SerializeField] private Look _openedWithReward;

        /// <summary>Raised with this chest on every click, whatever it is showing.</summary>
        public event Action<ChestView> Clicked;

        private void Awake()
        {
            _button.onClick.AddListener(() => Clicked?.Invoke(this));
        }

        public void ShowClosed()
        {
            Show(_closed);
        }

        /// <summary>Shows the chest as opening. Call again with a new progress, from 0 to 1, to move the bar.</summary>
        public void ShowOpening(float progress)
        {
            Show(_opening, showProgress: true);
            _progressFill.fillAmount = progress;
        }

        public void ShowOpened(bool hasReward)
        {
            Show(hasReward ? _openedWithReward : _openedEmpty);
        }

        private void Show(Look look, bool showProgress = false)
        {
            _background.color = look.Color;
            _label.text = look.Label;
            _progressBar.SetActive(showProgress);
        }
    }
}
