using System;
using System.Linq;
using Game.Core;
using UnityEngine;

namespace Game.Economy
{
    /// <summary>The Inspector version of <see cref="ResourceCatalog"/>.</summary>
    [CreateAssetMenu(fileName = nameof(ResourceCatalog), menuName = "Game/Resource Catalog")]
    public sealed class ResourceCatalogAsset : ConfigAsset<ResourceCatalog>
    {
        [SerializeField] private ResourceFields[] resources;

        public override ResourceCatalog ToConfig()
        {
            return new ResourceCatalog(resources
                .Select(resource => new ResourceDefinition(resource.Id, resource.DisplayName))
                .ToArray());
        }

        /// <summary>The Inspector fields of one <see cref="ResourceDefinition"/>.</summary>
        [Serializable]
        private sealed class ResourceFields
        {
            [SerializeField] private string id;
            [SerializeField] private string displayName;

            public string Id => id;
            public string DisplayName => displayName;
        }
    }
}
