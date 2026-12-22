using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Economy
{
    /// <summary>Shows the icon, name and amount of one resource. Contains no rules.</summary>
    public sealed class ResourceCounterView : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TMP_Text text;

        private string _displayName;

        /// <summary>Sets which resource this counter shows. Call once, right after creating it. Without an icon, only the text shows.</summary>
        public void Initialize(string displayName, Sprite icon)
        {
            _displayName = displayName;
            iconImage.sprite = icon;
            iconImage.gameObject.SetActive(icon != null);
        }

        public void ShowAmount(long amount)
        {
            text.text = $"{_displayName}: {amount}";
        }
    }
}
