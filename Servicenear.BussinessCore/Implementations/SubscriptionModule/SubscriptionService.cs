
using Framework.SharedCore.FeatureFlag;
using Servicenear.DataCore.IRepository.Subscription;
using Servicenear.ModelCore.Subscription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Implementations.SubscriptionModule
{
    public interface ISubscriptionService
    {
       Task<bool> CreateSubscriptionForNewUser(int branchID);
    }

    public class SubscriptionService : ISubscriptionService
    {
        readonly ISubscriptionMasterRepository _subscriptionMasterRepository;
        readonly IBranchSubscriptionRepository _branchSubscriptionRepository;
        readonly IFeatureFlagManager _featureFlagManager;

        public SubscriptionService(ISubscriptionMasterRepository subscriptionMasterRepository,
        IBranchSubscriptionRepository branchSubscriptionRepository,
          IFeatureFlagManager featureFlagManager)
        {
            _subscriptionMasterRepository = subscriptionMasterRepository;
            _branchSubscriptionRepository = branchSubscriptionRepository;
            _featureFlagManager = featureFlagManager;
        }

        public async Task<bool> CreateSubscriptionForNewUser(int branchID)
        {
            if (branchID < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(branchID));
            }

            var defaultSubscription = await GetDefaultSubscriptionForUser();

            var branchSubscription = defaultSubscription.Select(g => new BranchSubscriptionDto
            {
                BranchId = branchID,
                BzId = g.BzID,
                FeatureId = g.ID,
                IsActive = true,
                CreatedDatetime = DateTime.Now,
                UpdatedDatetime = DateTime.Now
            }).ToArray();

            return await _branchSubscriptionRepository.SaveBranchSubscription(branchSubscription);
        }

        private Task<IEnumerable<SubscriptionMasterDto>> GetDefaultSubscriptionForUser()
        {
            var defaultFeatures = _featureFlagManager.GetFeatureConfiguration(FlagNames.DefaultSubscriptionForNewUser);

            return _subscriptionMasterRepository.GetNewUserSubscription(defaultFeatures);
        }
    }
}

