
using Servicenear.BussinessCore.Interfaces;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Implementations
{
    public class SMSB : ISMSB
    {
        readonly ISmsRepository _smsRepo;

        public SMSB(ISmsRepository smsRepository)
        {
            _smsRepo = smsRepository;
        }
        public Task<IEnumerable<SentSms>> GetMessages(int branchId)
        {
            return _smsRepo.GetMessages(branchId);

        }
        public Task<int> InsertSms(SmsModel sms)
        {
            return _smsRepo.InsertSms(sms);
        }
        public Task<bool> IsSmsSentForJob(string jobNumber, int branchId)
        {
            return _smsRepo.IsSmsSentForJob(jobNumber,branchId);
        }

        public Task<int> UpdateSmsSentStatus(long key, bool sentStatus)
        {
            return _smsRepo.UpdateSmsSentStatus(key,sentStatus);
        }

    }
}
