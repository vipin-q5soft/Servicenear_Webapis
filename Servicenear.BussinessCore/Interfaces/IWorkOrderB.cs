using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Interfaces
{
    public interface IWorkOrderB
    {

        #region Job Related Methods
        Task<string> InsertWorkOrderWithBranchType(WorkOrderParms workOrderModel, string PassCode);
        Task<IEnumerable<BranchWorkCountModel>> GetBranchWorkOrderCount(DateTime Today, int BranchID);
        Task<BranchWorkTotalCountModel> GetTotalCountAndTodaysTotal(string BranchNatureType);
        Task<IEnumerable<BranchWorkCountModel>> GetBranchWorkOrderCount(string BranchType);
        Task<IEnumerable<BranchWorkCountModel>> GetSCList();
        Task<IEnumerable<ShopMaster>> GetShopNames();
        Task<IEnumerable<ModelMaster>> GetPhoneModelNames(string BranchType);
        Task<BranchValidationModel> GetBranchCredentials(BranchParms parms);
        Task<WorkDetailModelForSMS> UpdateWorkOrderStatusByBranchType(WorkOrderStatusParm workOrderModel);
        Task<BranchCustomerCareForSMS> GetBranchCustomerCare(int branchParam);
        Task<IEnumerable<WorkOrderEditDTO>> GetWorkOrderBYID(WorkOrderEditParms parms);
        Task<IEnumerable<WorkOrderModel>> GetWorkOrders(SearchParms parms);
        Task<WorkOrderPaymentWithTotal> GetWorkOrdersWithPayment(SearchParms parms);
        Task<UserWiseVersionModel> GetUserStatus(int UserID, double CurrentAndroidAppVersion, double CurrentIOSAppVersion);
        Task<WorkOrderModelWithTotal> GetWorkOrdersForUpdate(CheckDateParam parms);
        Task<PrintEnabledModel> GetPrinterSettings(BranchParms parms);
        Task<IEnumerable<StatusCountModel>> GetWorkOrderCount(SearchParms parms);
        Task<IEnumerable<TodayUpdateReurnModel>> GetTodayUpdates(TodayUpdatesParam parms);
        Task<IEnumerable<ManufactureMaster>> GetPhoneNames(string BranchType);
        Task<WorkOrderModelWithTotal> GetWorkOrdersWithTotalForSuperAdmin(SearchParms parms);
        Task<WorkOrderModelWithTotal> GetWorkOrdersWithTotal(SearchParms parms);
        Task<int> CheckAPI();
        Task<IEnumerable<ChangesOnlyModel>> GetChangesOfWorkOrder(WorkOrderEditParms parm);
        Task<IEnumerable<StatusModel>> GetStatusList(BranchParms parms);
        Task<IEnumerable<BranchDTO>> GetBranchesUnderCompany(BranchParms parm);
        Task<string> UpdateWorkOrderByBranchType(WorkEditDTO workOrderModel);
        Task<IEnumerable<InsertShop>> GetAllShops(int userId);
        Task<IEnumerable<BranchUserModel>> GetBranchUsers(BranchModel branch);
        Task<MessageParams> GetPasscodeByWorkId(long WorkId);
        Task<IEnumerable<DeviceTypeMaster>> GetDeviceTypes(string BranchType);
        Task<IEnumerable<StatusModel>> GetShopVisibleStatusesAPI(BranchParms parms);
        #endregion

    }
}
