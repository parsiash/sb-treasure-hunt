using TMPro;
using UnityEngine;

namespace Game.Economy
{
    /// <summary>Shows the name and amount of one resource. Contains no rules.</summary>
    public sealed class ResourceCounterView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private string _format;

        private string _displayName;

        /// <summary>Sets which resource this counter shows. Call once, right after creating it.</summary>
        public void Initialize(string displayName)
        {
            _displayName = displayName;
        }

        public void ShowAmount(long amount)
        {
            _text.text = string.Format(_format, _displayName, amount);
        }
    }
}
