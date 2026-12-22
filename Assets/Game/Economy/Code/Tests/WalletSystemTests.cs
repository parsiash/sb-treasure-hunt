using System.Collections.Generic;
using NUnit.Framework;

namespace Game.Economy.Tests
{
    /// <summary>Covers the wallet rules: starting amounts, adding, and rejecting invalid additions.</summary>
    public sealed class WalletSystemTests
    {
        private const string Coins = "coins";
        private const string Gems = "gems";

        private WalletSystem _wallet;
        private List<string> _changes;

        [SetUp]
        public void SetUp()
        {
            _wallet = new WalletSystem(new ResourceCatalog(new[]
            {
                new ResourceDefinition(Coins, "Coins"),
                new ResourceDefinition(Gems, "Gems")
            }));
            _changes = new List<string>();
            _wallet.Changed += _changes.Add;
        }

        /// <summary>Every resource is there from the start, so the HUD can show it before any reward.</summary>
        [Test]
        public void NewWallet_HasEveryCatalogResourceAtZero()
        {
            Assert.That(_wallet.Model.Amounts, Is.EquivalentTo(new Dictionary<string, long> { [Coins] = 0, [Gems] = 0 }));
        }

        /// <summary>Amounts add up, leave other resources alone, and each addition is reported once.</summary>
        [Test]
        public void Add_AccumulatesOnlyThatResource_AndRaisesChanged()
        {
            _wallet.Add(new Resource(Coins, 50));
            _wallet.Add(new Resource(Coins, 25));

            Assert.That(_wallet.Model.Amounts[Coins], Is.EqualTo(75));
            Assert.That(_wallet.Model.Amounts[Gems], Is.EqualTo(0));
            Assert.That(_changes, Is.EqualTo(new[] { Coins, Coins }));
        }

        /// <summary>An unknown resource or a non-positive amount changes nothing and reports nothing.</summary>
        [TestCase("wood", 10)]
        [TestCase(Coins, 0)]
        [TestCase(Coins, -10)]
        public void Add_Invalid_IsRejectedAndChangesNothing(string resourceId, long amount)
        {
            Assert.That(_wallet.Add(new Resource(resourceId, amount)).IsSuccess, Is.False);

            Assert.That(_wallet.Model.Amounts, Is.EquivalentTo(new Dictionary<string, long> { [Coins] = 0, [Gems] = 0 }));
            Assert.That(_changes, Is.Empty);
        }
    }
}
