using Newtonsoft.Json;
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

    public class WorkOrderB : IWorkOrderB
    {
        readonly IWorkOrderRepository _workOrderRepo;
        public WorkOrderB(IWorkOrderRepository workOrderRepo)
        {

            _workOrderRepo = workOrderRepo;
        }
        #region Job Related Methods

        public async Task<string> InsertWorkOrderWithBranchType(WorkOrderParms workOrderModel, string PassCode)
        {
            return await _workOrderRepo.InsertWorkOrderWithBranchType(workOrderModel, PassCode);
        }

        public async Task<IEnumerable<BranchWorkCountModel>> GetBranchWorkOrderCount(DateTime Today, int BranchID)
        {
            return await _workOrderRepo.GetBranchWorkOrderCount(Today, BranchID);
        }

        public async Task<BranchWorkTotalCountModel> GetTotalCountAndTodaysTotal(string BranchNatureType)
        {
            return await _workOrderRepo.GetTotalCountAndTodaysTotal(BranchNatureType);
        }

        public async Task<IEnumerable<BranchWorkCountModel>> GetBranchWorkOrderCount(string BranchType)
        {
            return await _workOrderRepo.GetBranchWorkOrderCount(BranchType);
        }
        public async Task<IEnumerable<BranchWorkCountModel>> GetSCList()
        {
            return await _workOrderRepo.GetSCList();
        }

        public async Task<IEnumerable<ShopMaster>> GetShopNames()
        {
            return await _workOrderRepo.GetShopNames();

        }
        public async Task<IEnumerable<ModelMaster>> GetPhoneModelNames(string BranchType)
        {
            return await _workOrderRepo.GetPhoneModelNames(BranchType);
        }
        public Task<BranchValidationModel> GetBranchCredentials(BranchParms parms)
        {

            return _workOrderRepo.GetBranchCredentials(parms);

        }
        public Task<WorkDetailModelForSMS> UpdateWorkOrderStatusByBranchType(WorkOrderStatusParm workOrderStatusModel)
        {

            return _workOrderRepo.UpdateWorkOrderStatusByBranchType(workOrderStatusModel);
        }

        public Task<BranchCustomerCareForSMS> GetBranchCustomerCare(int branchParam)
        {
            return _workOrderRepo.GetBranchCustomerCare(branchParam);
        }
        public async Task<IEnumerable<WorkOrderEditDTO>> GetWorkOrderBYID(WorkOrderEditParms parms)
        {
            IEnumerable<WorkOrderEditDTO> workOrder = await _workOrderRepo.GetWorkOrderBYID(parms);
            string cost = await _workOrderRepo.GetServicePayment(parms);

            if (workOrder != null && workOrder.Any() && !string.IsNullOrEmpty(cost))
                workOrder.ToList()[0].ServiceCost = cost;

            return workOrder;
        }

        public Task<IEnumerable<WorkOrderModel>> GetWorkOrders(SearchParms parms)
        {
            return _workOrderRepo.GetWorkOrders(parms);
        }

        public async Task<WorkOrderPaymentWithTotal> GetWorkOrdersWithPayment(SearchParms parms)
        {
            IEnumerable<WorkOrderPaymentModel> orders = await _workOrderRepo.GetWorkOrdersWithPayment(parms);
            int ordersTotalCount = await _workOrderRepo.GetWorkOrdersTotalCountWithPayment(parms);
            WorkOrderPaymentWithTotal workOrder = new WorkOrderPaymentWithTotal();
            workOrder.WorkOrders = orders.ToList();
            workOrder.TotalOrderCount = ordersTotalCount;
            return workOrder;
        }

        public async Task<UserWiseVersionModel> GetUserStatus(int UserID, double CurrentAndroidAppVersion, double CurrentIOSAppVersion)
        {
            UserWiseVersionModel versionModel = new UserWiseVersionModel();
            versionModel.UserActvieStatus = await _workOrderRepo.GetUserStatus(UserID);
            if (versionModel.UserActvieStatus)
            {
                DeviceTypeModel UserAppVersion = await _workOrderRepo.GetUserWiseAppVersion(UserID);
                double CurrentAppVersion = 0;
                if (UserAppVersion != null)
                {
                    if (UserAppVersion.DeviceType == "Android")
                    {
                        CurrentAppVersion = CurrentAndroidAppVersion;
                    }
                    else
                    {
                        CurrentAppVersion = CurrentIOSAppVersion;
                    }
                    if (Convert.ToDouble(UserAppVersion.AppVersion) < CurrentAppVersion)
                    {
                        versionModel.UpdateStatus = "Update";
                    }
                    else
                    {
                        versionModel.UpdateStatus = "No Update";
                    }
                }
                else
                {
                    versionModel.UpdateStatus = "Update";
                }

            }
            else
            {
                versionModel.UpdateStatus = "No Update";
            }


            return versionModel;

            //Task<string> GetUserWiseAppVersion(int UserID)
        }

        public async Task<WorkOrderModelWithTotal> GetWorkOrdersForUpdate(CheckDateParam parms)
        {
            bool OfflineStatus = await _workOrderRepo.GetOfflineStatus(parms.UserID);
            if (!OfflineStatus)
            {
                return null;
            }
            else
            {
                IEnumerable<WorkOrderModel> orders = await _workOrderRepo.GetWorkOrders(parms);
                int ordersTotalCount = await _workOrderRepo.GetWorkOrdersTotalCount(parms);
                WorkOrderModelWithTotal workOrder = new WorkOrderModelWithTotal();
                workOrder.WorkOrders = orders.ToList();
                workOrder.TotalOrderCount = ordersTotalCount;
                return workOrder;
            }
        }

        public async Task<PrintEnabledModel> GetPrinterSettings(BranchParms parms)
        {
            PrintEnabledSettings PrintersettingsJson = await _workOrderRepo.GetPrinterSettings(parms);

            PrinterSettings printSettings = JsonConvert.DeserializeObject<PrinterSettings>(PrintersettingsJson.PrintSettings);
            PrintEnabledModel ReturnData = new PrintEnabledModel();
            ReturnData.PrintSettings = printSettings;
            ReturnData.PrintEnabled = PrintersettingsJson.PrintEnabled;
            return ReturnData;

        }

        public Task<IEnumerable<StatusCountModel>> GetWorkOrderCount(SearchParms parms)
        {
            return _workOrderRepo.GetWorkOrderCount(parms);
        }

        public async Task<IEnumerable<TodayUpdateReurnModel>> GetTodayUpdates(TodayUpdatesParam parms)
        {
            IEnumerable<TodayUpdatesModel> todayUpdates = await _workOrderRepo.GetTodayUpdates(parms);
            List<TodayUpdateReurnModel> todayUpdatesList = new List<TodayUpdateReurnModel>();
            var distinctWorkCodes = todayUpdates
                        .Select(m => m.WorkCode)
                        .Distinct()
                        .ToList();
            // var olist = todayUpdates.GroupBy(e => e.WorkCode).Select(m => new { m.Key }).ToList();
            foreach (string workCode in distinctWorkCodes)
            {
                var orders = todayUpdates.Where(e => e.WorkCode == workCode).ToList();
                for (int i = 0; i < orders.Count(); i++)
                {
                    if (i != orders.Count() - 1)
                    {

                        TodayUpdateReurnModel todayUpdate = new TodayUpdateReurnModel();
                        todayUpdate.ID = orders[i].ID;
                        todayUpdate.WorkName = orders[i].Manufacture + " - " + orders[i].ModelName + " - " + orders[i].WorkCode;
                        todayUpdate.CurrentStatus = orders[i].WorkStatus;
                        todayUpdate.ServiceDescription = orders[i].ServiceDescription;
                        if (orders.Count() < 2)
                        {
                            todayUpdate.PreviousStatus = await _workOrderRepo.GetPreviousStatus(orders[i].WorkCode);
                        }
                        else
                        {
                            todayUpdate.PreviousStatus = orders[i + 1].WorkStatus;
                            if (orders.Count() == 2)
                            { i = orders.Count(); }
                        }

                        todayUpdatesList.Add(todayUpdate);
                    }
                }
            }
            return todayUpdatesList.OrderByDescending(e => e.ID);
        }

        public Task<IEnumerable<ManufactureMaster>> GetPhoneNames(string BranchType)
        {
            return _workOrderRepo.GetPhoneNames(BranchType);
        }
        public async Task<WorkOrderModelWithTotal> GetWorkOrdersWithTotal(SearchParms parms)
        {
            IEnumerable<WorkOrderModel> orders = await _workOrderRepo.GetWorkOrders(parms);
            int ordersTotalCount = await _workOrderRepo.GetWorkOrdersTotalCount(parms);
            WorkOrderModelWithTotal workOrder = new WorkOrderModelWithTotal();
            workOrder.WorkOrders = orders.ToList();
            workOrder.TotalOrderCount = ordersTotalCount;
            return workOrder;
        }
        public async Task<WorkOrderModelWithTotal> GetWorkOrdersWithTotalForSuperAdmin(SearchParms parms)
        {
            IEnumerable<WorkOrderModel> orders = await _workOrderRepo.GetWorkOrdersForSuperAdmin(parms);
            int ordersTotalCount = await _workOrderRepo.GetWorkOrdersTotalCountForSuperAdmin(parms);
            WorkOrderModelWithTotal workOrder = new WorkOrderModelWithTotal();
            workOrder.WorkOrders = orders.ToList();
            workOrder.TotalOrderCount = ordersTotalCount;
            return workOrder;
        }

        public Task<int> CheckAPI()
        {
            return _workOrderRepo.CheckAPI();
        }

        public Task<IEnumerable<ChangesOnlyModel>> GetChangesOfWorkOrder(WorkOrderEditParms parm)
        {
            return _workOrderRepo.GetChangesOfWorkOrder(parm);
        }
        public Task<IEnumerable<StatusModel>> GetStatusList(BranchParms parms)
        {
            return _workOrderRepo.GetStatusList(parms);
        }
        public Task<IEnumerable<BranchDTO>> GetBranchesUnderCompany(BranchParms parm)
        {
            return _workOrderRepo.GetBranchesUnderCompany(parm);
        }
        public Task<string> UpdateWorkOrderByBranchType(WorkEditDTO workOrderModel)
        {
            return _workOrderRepo.UpdateWorkOrderByBranchType(workOrderModel);
        }
        public Task<IEnumerable<InsertShop>> GetAllShops(int userId)
        {
            return _workOrderRepo.GetAllUserShops(userId);
        }
        public Task<IEnumerable<BranchUserModel>> GetBranchUsers(BranchModel branch)
        {
            return _workOrderRepo.GetBranchUsers(branch);

        }
        public Task<MessageParams> GetPasscodeByWorkId(long WorkId)
        {
            return _workOrderRepo.GetPasscodeByWorkId(WorkId);
        }
        public Task<IEnumerable<DeviceTypeMaster>> GetDeviceTypes(string BranchType)
        {
            return _workOrderRepo.GetDeviceTypes(BranchType);
        }
        public Task<IEnumerable<StatusModel>> GetShopVisibleStatusesAPI(BranchParms parms)
        {
            return _workOrderRepo.GetShopVisibleStatusesAPI(parms);
        }

      
        #endregion


    }
}
