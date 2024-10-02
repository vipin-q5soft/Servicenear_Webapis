using Servicenear.ModelCore.Subscription;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Servicenear.DataCore.IRepository.Subscription
{
    public interface ISubscriptionMasterRepository
    {
         /// <summary>
        /// Get Feature in the Subscription Master Like Create Sms job, whatsapp share, reports
        /// </summary>
        /// <returns></returns> <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<SubscriptionMasterDto>> GetActiveFeatures();
        

        /// <summary>
        /// This will get default user subscription feature master. The ids are passed from configuration
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<SubscriptionMasterDto>> GetNewUserSubscription(IEnumerable<int> ids);
        
    }

}