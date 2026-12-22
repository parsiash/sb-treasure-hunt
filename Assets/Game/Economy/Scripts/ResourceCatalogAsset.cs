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
        [SerializeField] private ResourceFields[] _resources;

        public override ResourceCatalog ToConfig()
        {
            return new ResourceCatalog(_resources
                .Select(resource => new ResourceDefinition(resource.Id, resource.DisplayName))
                .ToArray());
        }

        /// <summary>The Inspector fields of one <see cref="ResourceDefinition"/>.</summary>
        [Serializable]
        private sealed class ResourceFields
        {
            [SerializeField] private string _id;
            [SerializeField] private string _displayName;

            public string Id => _id;
            public string DisplayName => _displayName;
        }
    }
}
