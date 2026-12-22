using System;
using UnityEngine;

namespace Game.Economy
{
    /// <summary>The icon of each resource. Kept apart from <see cref="ResourceCatalog"/>, which is plain data without Unity types.</summary>
    [CreateAssetMenu(fileName = nameof(ResourceIcons), menuName = "Game/Resource Icons")]
    public sealed class ResourceIcons : ScriptableObject
    {
        [SerializeField] private IconFields[] icons;

        /// <summary>Returns the resource's icon, or null if it has none.</summary>
        public Sprite GetIcon(string resourceId)
        {
            foreach (IconFields fields in icons)
            {
                if (fields.ResourceId == resourceId)
                {
                    return fields.Icon;
                }
            }

            return null;
        }

        /// <summary>The Inspector fields of one icon.</summary>
        [Serializable]
        private sealed class IconFields
        {
            [SerializeField] private string resourceId;
            [SerializeField] private Sprite icon;

            public string ResourceId => resourceId;
            public Sprite Icon => icon;
        }
    }
}
