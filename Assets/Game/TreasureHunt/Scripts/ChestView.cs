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

        [Header("Looks")]
        [SerializeField] private Look _closed;
        [SerializeField] private Look _opening;
        [SerializeField] private Look _openedEmpty;
        [SerializeField] private Look _openedWithReward;

        /// <summary>Raised on every click, whatever the chest is showing.</summary>
        public event Action Clicked;

        private void Awake()
        {
            _button.onClick.AddListener(() => Clicked?.Invoke());
        }

        public void ShowClosed()
        {
            Show(_closed);
        }

        public void ShowOpening()
        {
            Show(_opening);
        }

        public void ShowOpened(bool hasReward)
        {
            Show(hasReward ? _openedWithReward : _openedEmpty);
        }

        private void Show(Look look)
        {
            _background.color = look.Color;
            _label.text = look.Label;
        }
    }
}
