using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.DataCore.IRepository
{
    public interface IWorkOrderRepository
    {
        #region Job Related Methods
        Task<string> InsertWorkOrderWithBranchType(WorkOrderParms workOrderModel, string PassCode);
        Task<IEnumerable<BranchWorkCountModel>> GetBranchWorkOrderCount(DateTime Today, int BranchID);
        Task<BranchWorkTotalCountModel> GetTotalCountAndTodaysTotal(string BranchNatureType);
        Task<IEnumerable<BranchWorkCountModel>> GetBranchWorkOrderCount(string BranchType);
        Task<IEnumerable<BranchWorkCountModel>> GetSCList();
        Task<IEnumerable<ShopMaster>> GetShopNames();
        Task<IEnumerable<ModelMaster>> GetPhoneModelNames(string BranchType);
        Task<BranchValidationModel> GetBranchCredentials(BranchParms Params);
        Task<WorkDetailModelForSMS> UpdateWorkOrderStatusByBranchType(WorkOrderStatusParm workOrderModel);
        Task<BranchCustomerCareForSMS> GetBranchCustomerCare(int branchParam);
        Task<IEnumerable<WorkOrderEditDTO>> GetWorkOrderBYID(WorkOrderEditParms parms);
        Task<bool> GetUserStatus(int UserID);
        Task<string> GetServicePayment(WorkOrderEditParms parms);
        Task<IEnumerable<WorkOrderModel>> GetWorkOrders(SearchParms parms);
        Task<IEnumerable<WorkOrderModel>> GetWorkOrders(CheckDateParam parms);
        Task<IEnumerable<WorkOrderPaymentModel>> GetWorkOrdersWithPayment(SearchParms parms);
        Task<int> GetWorkOrdersTotalCountWithPayment(SearchParms parms);
        Task<DeviceTypeModel> GetUserWiseAppVersion(int UserID);
        Task<int> GetWorkOrdersTotalCount(SearchParms parms);
        Task<int> GetWorkOrdersTotalCount(CheckDateParam parms);
        Task<bool> GetOfflineStatus(int UserID);
        Task<PrintEnabledSettings> GetPrinterSettings(BranchParms parms);
        Task<IEnumerable<StatusCountModel>> GetWorkOrderCount(SearchParms parms);
        Task<IEnumerable<TodayUpdatesModel>> GetTodayUpdates(TodayUpdatesParam parms);
        Task<string> GetPreviousStatus(string workCode);
        Task<IEnumerable<ManufactureMaster>> GetPhoneNames(string BranchType);
        Task<int> GetWorkOrdersTotalCountForSuperAdmin(SearchParms parms);
        Task<IEnumerable<WorkOrderModel>> GetWorkOrdersForSuperAdmin(SearchParms parms);
        Task<int> CheckAPI();
        Task<IEnumerable<ChangesOnlyModel>> GetChangesOfWorkOrder(WorkOrderEditParms workorderModel);
        Task<IEnumerable<StatusModel>> GetStatusList(BranchParms parms);
        Task<IEnumerable<BranchDTO>> GetBranchesUnderCompany(BranchParms parm);
        Task<string> UpdateWorkOrderByBranchType(WorkEditDTO workOrderModel);
        Task<IEnumerable<InsertShop>> GetAllUserShops(int userId);
        Task<IEnumerable<BranchUserModel>> GetBranchUsers(BranchModel branch);
        Task<MessageParams> GetPasscodeByWorkId(long WorkId);
        Task<IEnumerable<DeviceTypeMaster>> GetDeviceTypes(string BranchType);
        Task<IEnumerable<StatusModel>> GetShopVisibleStatusesAPI(BranchParms parms);
        #endregion
    }
}
