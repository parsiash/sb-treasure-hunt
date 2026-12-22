using Game.Core;
using Game.Economy;

namespace Game.Rewards
{
    /// <summary>Gives rewards to the player, so features that hand them out don't need to know where they end up.</summary>
    public sealed class RewardSystem
    {
        private readonly WalletSystem _wallet;

        public RewardSystem(WalletSystem wallet)
        {
            _wallet = wallet;
        }

        /// <summary>Gives the reward once per call. Fails for an unsupported type, or if its destination rejects it.</summary>
        public LogicOperationResult Grant(IReward reward)
        {
            switch (reward)
            {
                case ResourceReward resourceReward:
                    return _wallet.Add(resourceReward.Resource);
                default:
                    return LogicOperationResult.Fail($"Rewards of type '{reward?.GetType().Name}' can't be granted.");
            }
        }
    }
}
