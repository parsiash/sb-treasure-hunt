using NUnit.Framework;

namespace Game.Economy.Tests
{
    /// <summary>Covers rejecting a catalog the wallet couldn't use.</summary>
    public sealed class ResourceCatalogTests
    {
        /// <summary>The wallet keeps one amount per id, so two resources can't share one.</summary>
        [Test]
        public void NewCatalog_WithADuplicateId_IsRejected()
        {
            Assert.That(
                () => new ResourceCatalog(new[] { new ResourceDefinition("coins", "Coins"), new ResourceDefinition("coins", "Gold") }),
                Throws.ArgumentException);
        }
    }
}
