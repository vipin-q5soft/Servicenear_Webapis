using Servicenear.BussinessCore.Interfaces;
using Servicenear.DataCore.IRepository;
using Servicenear.DataCore.Repository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Implementations
{
    public class MbillB: IMbillB
    {
        readonly IMbillRepository _MBillRepo;

        public MbillB(IMbillRepository MBillRepository)
        {
            _MBillRepo = MBillRepository;

        }
        public async Task<MbillDataModel> CheckCustomerPasscode(PasscodeParms parms)
        {
            BillTypeModel billType = await _MBillRepo.CheckCustomerPasscode(parms);
            MbillDataModel Mbill = new MbillDataModel();
            if (billType != null)
            {

                Mbill.BillType = billType.BillType;
                if (billType.BillType == "Billing")
                {
                    CustomerBill billDetails = new CustomerBill();
                    billDetails.billDetails = await Task.Run(() => _MBillRepo.GetBillDetails(billType.BillID));
                    BillHeaderModel billHeader = await _MBillRepo.GetBillHeader(billType.BillID);
                    billDetails.billHeader = billHeader;
                    Mbill.ReturnData = billDetails;
                }
                else if (billType.BillType == "Service")
                {
                    IEnumerable<WorkDetailsForMbill> workOrder = await _MBillRepo.GetWorkOrderByIDForTrack(billType.BillID);
                    Mbill.ReturnData = workOrder;
                }

            }
            return Mbill;
        }

        public async Task<MBillBranchModel> GetShopNameByPasscode(string Passcode)
        {
            MBillBranchModel shopName = await _MBillRepo.GetShopNameByPasscode(Passcode);
            return shopName;
        }
    }
}
