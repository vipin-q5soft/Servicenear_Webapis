using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Interfaces
{
    public interface IMbillB
    {
        Task<MbillDataModel> CheckCustomerPasscode(PasscodeParms parms);
        Task<MBillBranchModel> GetShopNameByPasscode(string Passcode);
    }
}
