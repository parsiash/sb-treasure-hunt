namespace Game.Economy
{
    /// <summary>Describes one kind of resource: the id used by the logic and the name shown to the player.</summary>
    public sealed class ResourceDefinition
    {
        public string Id { get; }
        public string DisplayName { get; }

        public ResourceDefinition(string id, string displayName)
        {
            Id = id;
            DisplayName = displayName;
        }
    }
}
