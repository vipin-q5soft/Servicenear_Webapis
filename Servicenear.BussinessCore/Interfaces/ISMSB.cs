using Servicenear.ModelCore.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Interfaces
{
    public interface ISMSB
    {
        Task<IEnumerable<SentSms>> GetMessages(int branchId);
        Task<int> InsertSms(SmsModel sms);
        Task<bool> IsSmsSentForJob(string jobNumber, int branchId);
        Task<int> UpdateSmsSentStatus(long key, bool sentStatus);
    }
}
