using System;
using TMPro;
using UnityEngine;

namespace Game.App
{
    /// <summary>Covers the time before the game is ready: shows that it is loading, or that loading failed.</summary>
    public sealed class LoadScreen : MonoBehaviour
    {
        [SerializeField] private TMP_Text loadingText;
        [SerializeField] private LoadErrorPopup errorPopup;

        public event Action RestartClicked;

        private void Awake()
        {
            errorPopup.RestartClicked += () => RestartClicked?.Invoke();
        }

        public void ShowLoading()
        {
            gameObject.SetActive(true);
            loadingText.gameObject.SetActive(true);
            errorPopup.Hide();
        }

        /// <summary>Replaces the loading text with the error popup, which offers a restart.</summary>
        public void ShowError()
        {
            gameObject.SetActive(true);
            loadingText.gameObject.SetActive(false);
            errorPopup.Show();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
