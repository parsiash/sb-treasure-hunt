using Game.Economy;

namespace Game.Rewards
{
    /// <summary>A reward that adds a resource to the wallet.</summary>
    public sealed class ResourceReward : IReward
    {
        public Resource Resource { get; }

        public ResourceReward(Resource resource)
        {
            Resource = resource;
        }
    }
}
