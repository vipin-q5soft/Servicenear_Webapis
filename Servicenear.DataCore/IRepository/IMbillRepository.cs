using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.DataCore.IRepository
{
   public interface IMbillRepository
    {
        Task<BillTypeModel> CheckCustomerPasscode(PasscodeParms parms);
        Task<MBillBranchModel> GetShopNameByPasscode(string Passcode);
        Task<BillHeaderModel> GetBillHeader(string BillID);
        Task<IEnumerable<BillDetailModel>> GetBillDetails(string BillID);
        Task<IEnumerable<WorkDetailsForMbill>> GetWorkOrderByIDForTrack(string WorkID);
    }
}
