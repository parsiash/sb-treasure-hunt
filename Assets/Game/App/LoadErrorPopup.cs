using System;
using UnityEngine;
using UnityEngine.UI;

namespace Game.App
{
    /// <summary>Tells the player that the game couldn't load, and offers to try again.</summary>
    public sealed class LoadErrorPopup : MonoBehaviour
    {
        [SerializeField] private Button _restartButton;

        public event Action RestartClicked;

        private void Awake()
        {
            _restartButton.onClick.AddListener(() => RestartClicked?.Invoke());
        }

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
