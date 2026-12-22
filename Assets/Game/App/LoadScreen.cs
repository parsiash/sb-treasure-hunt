using UnityEngine;

namespace Game.App
{
    /// <summary>Tells the player that the game is loading.</summary>
    public sealed class LoadScreen : MonoBehaviour
    {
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
