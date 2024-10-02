using Servicenear.ModelCore.Subscription;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Servicenear.DataCore.IRepository.Subscription
{
    public interface IBranchSubscriptionRepository
    {
        Task<bool> SaveBranchSubscription(IEnumerable<BranchSubscriptionDto> branchSubscriptions);
    }
}