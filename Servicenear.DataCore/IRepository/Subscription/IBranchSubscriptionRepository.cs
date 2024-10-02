using Servicenear.ModelCore.Subscription;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Servicenear.DataCore.IRepository.Subscription
{
    public interface IBranchSubscriptionRepository
    {
        Task<bool> SaveBranchSubscription(IEnumerable<BranchSubscriptionDto> branchSubscriptions);

        /// <summary>
        /// Get Branch subscription information
        /// </summary>
        /// <param name="branchId"></param>
        /// <returns></returns>
        Task<IEnumerable<BranchSubscriptionDto>> GetBranchSubscriptionsByBranchIdAsync(int branchId);
    }
}