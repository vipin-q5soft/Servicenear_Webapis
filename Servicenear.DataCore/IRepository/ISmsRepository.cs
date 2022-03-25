using Servicenear.ModelCore.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Servicenear.DataCore.IRepository
{
    public interface ISmsRepository
    {
        Task<IEnumerable<SentSms>> GetMessages(int branchId);
        Task<int> InsertSms(SmsModel sms);
        Task<int> UpdateSmsSentStatus(long key, bool sentStatus);

        /// <summary>
        /// Sms sent status for job
        /// </summary>
        /// <param name="jobNumber">The jobnumber eg : Q501</param>
        /// <param name="branchId">The branch id</param>
        /// <returns>bool</returns>
        Task<bool> IsSmsSentForJob(string jobNumber, int branchId);
    }
}