using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Economy
{
    /// <summary>Every resource in the game, in display order. Plain data, so it can come from an asset or a server.</summary>
    public sealed class ResourceCatalog
    {
        public IReadOnlyList<ResourceDefinition> Resources { get; }

        public ResourceCatalog(IReadOnlyList<ResourceDefinition> resources)
        {
            var ids = new HashSet<string>();
            foreach (ResourceDefinition resource in resources)
            {
                if (!ids.Add(resource.Id))
                {
                    throw new ArgumentException($"Resource '{resource.Id}' is in the catalog more than once.");
                }
            }

            Resources = resources;
        }

        public bool Contains(string resourceId)
        {
            return Resources.Any(resource => resource.Id == resourceId);
        }
    }
}
