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
            Resources = resources;
        }

        public bool Contains(string resourceId)
        {
            return Resources.Any(resource => resource.Id == resourceId);
        }
    }
}
