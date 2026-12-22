namespace Game.Economy
{
    /// <summary>An amount of one resource, such as 50 coins.</summary>
    public readonly struct Resource
    {
        public string Id { get; }
        public long Amount { get; }

        public Resource(string id, long amount)
        {
            Id = id;
            Amount = amount;
        }

        public override string ToString()
        {
            return $"{Amount} {Id}";
        }
    }
}
