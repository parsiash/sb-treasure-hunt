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
            public Sprite Icon;
            public string Label;
        }

        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private Image iconImage;
        [SerializeField] private TMP_Text label;
        [SerializeField] private GameObject progressBar;
        [SerializeField] private Image progressFill;

        [Header("Looks")]
        [SerializeField] private Look closed;
        [SerializeField] private Look opening;
        [SerializeField] private Look openedEmpty;
        [SerializeField] private Look openedWithReward;

        private int _index;

        /// <summary>Raised with this chest's index on every click, whatever it is showing.</summary>
        public event Action<int> Clicked;

        private void Awake()
        {
            button.onClick.AddListener(() => Clicked?.Invoke(_index));
        }

        /// <summary>Sets which chest of the round this view shows. Call once, right after creating it.</summary>
        public void Initialize(int index)
        {
            _index = index;
        }

        /// <summary>Changes the chest's look. The progress bar shows only while opening, and starts empty.</summary>
        public void ShowStatus(ChestViewStatus status)
        {
            Look look = GetLook(status);
            background.color = look.Color;
            iconImage.sprite = look.Icon;
            label.text = look.Label;

            progressBar.SetActive(status == ChestViewStatus.Opening);
            SetOpeningProgress(0f);
        }

        /// <summary>Moves only the bar. Progress goes from 0 to 1.</summary>
        public void SetOpeningProgress(float progress)
        {
            progressFill.fillAmount = progress;
        }

        private Look GetLook(ChestViewStatus status)
        {
            return status switch
            {
                ChestViewStatus.Closed => closed,
                ChestViewStatus.Opening => opening,
                ChestViewStatus.OpenedEmpty => openedEmpty,
                ChestViewStatus.OpenedWithReward => openedWithReward,
                _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
            };
        }
    }
}
