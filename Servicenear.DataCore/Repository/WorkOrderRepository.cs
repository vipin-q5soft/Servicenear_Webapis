using Business.Shared.Security;
using Business.Shared.Serialization;
using Dapper;
using Framework.Shared;
using Google.Protobuf.WellKnownTypes;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Servicenear.Data.Infrastructure;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Servicenear.DataCore.Repository
{
    public class WorkOrderRepository : ConnectionBase, IWorkOrderRepository
    {

        public WorkOrderRepository(IConfiguration configuration) : base(configuration)
        {

        }
        public WorkOrderRepository(string connection) :
         base(connection)
        {

        }

        //public WorkOrderRepository(IDbConnection Connection) : base(Connection)
        //{

        //}

        #region Job Related Methods
        public async Task<string> InsertWorkOrderWithBranchType(WorkOrderParms workOrderModel, string PassCode)
        {
            try
            {
                if (workOrderModel == null)
                    throw new ArgumentNullException("Input is null or empty");

                DynamicParameters param = new DynamicParameters();
                param.Add("@Manufacture", workOrderModel.ManufactureName, DbType.String, ParameterDirection.Input, -1);
                param.Add("@ModelName", workOrderModel.ModelName, DbType.String, ParameterDirection.Input, -1);
                param.Add("@WorkCaption", workOrderModel.WorkDescription, DbType.String, ParameterDirection.Input, -1);
                param.Add("@WorkDescription", workOrderModel.WorkDescription, DbType.String, ParameterDirection.Input, -1);
                param.Add("@WorkStatus", workOrderModel.WorkStatus, DbType.String, ParameterDirection.Input, -1);
                param.Add("@CreatedOn", DateTime.Now, DbType.DateTime, ParameterDirection.Input, -1);
                param.Add("@DeliverDate", Convert.ToDateTime(workOrderModel.DeliveryDate), DbType.DateTime, ParameterDirection.Input, -1);
                param.Add("@UpdatedOn", DateTime.Now, DbType.DateTime, ParameterDirection.Input, -1);
                param.Add("@CreatedBy", Convert.ToInt32(workOrderModel.CreatedBy), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@BranchID", Convert.ToInt32(workOrderModel.BranchID), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@IMEI", workOrderModel.IMEI, DbType.String, ParameterDirection.Input, -1);
                param.Add("@ContactPerson", workOrderModel.ContactPerson, DbType.String, ParameterDirection.Input, -1);
                param.Add("@contactNo", workOrderModel.ContactNo, DbType.String, ParameterDirection.Input, -1);
                param.Add("@EmailID", workOrderModel.EmailID, DbType.String, ParameterDirection.Input, -1);
                param.Add("@ISSMS", Convert.ToBoolean(workOrderModel.ISSMS), DbType.Boolean, ParameterDirection.Input, -1);
                param.Add("@ContactAddress", workOrderModel.ContactAddress, DbType.String, ParameterDirection.Input, -1);
                param.Add("@Accessories", workOrderModel.Accessories, DbType.String, ParameterDirection.Input, -1);
                param.Add("@PassCode", PassCode, DbType.String, ParameterDirection.Input, -1);
                param.Add("@Pattern", workOrderModel.Pattern, DbType.String, ParameterDirection.Input, -1);
                param.Add("@ShopName", workOrderModel.ShopName, DbType.String, ParameterDirection.Input, -1);

                double MinServiceCost = 0;
                double.TryParse(workOrderModel.MinServiceCost, out MinServiceCost);
                double MaxServiceCost = 0;
                double.TryParse(workOrderModel.MaxServiceCost, out MaxServiceCost);
                double AdvanceServiceCost = 0;
                double.TryParse(workOrderModel.AdvanceServiceCost, out AdvanceServiceCost);

                param.Add("@MinServiceCost", MinServiceCost);
                param.Add("@MaxServiceCost", MaxServiceCost);
                param.Add("@AdvanceServiceCost", AdvanceServiceCost);
                workOrderModel.WorkStatus = "Created";

                //param.Add("@CurrentFieldData", JsonConvert.SerializeObject(workOrderModel), DbType.String, ParameterDirection.Input, -1);
                param.Add("@AssignedUserID", workOrderModel.AssignedUserID, DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@AssignedUser", workOrderModel.AssignedUser, DbType.String, ParameterDirection.Input, -1);
                param.Add("@DeviceType", workOrderModel.DeviceType, DbType.String, ParameterDirection.Input, -1);
                param.Add("@BranchType", workOrderModel.BranchType, DbType.String, ParameterDirection.Input, -1);
                param.Add("@IsBooking", workOrderModel.IsBooking, DbType.Boolean, ParameterDirection.Input, -1);
                //param.Add("@ForCompany", Convert.ToInt32(workOrderModel.ForCompany), DbType.Int32, ParameterDirection.Input, -1);

                param.Add("@DeviceImage", workOrderModel.DeviceImage, DbType.String, ParameterDirection.Input, -1);
                param.Add("@ApprovedAmount", workOrderModel.ApprovedAmount, DbType.Double, ParameterDirection.Input, -1);
                param.Add("@Cost", workOrderModel.Cost, DbType.Double, ParameterDirection.Input, -1);
                param.Add("@Payment", workOrderModel.Payment, DbType.Double, ParameterDirection.Input, -1);
                param.Add("@Discount", workOrderModel.Discount, DbType.Double, ParameterDirection.Input, -1);
                param.Add("@Balance", workOrderModel.Balance, DbType.Double, ParameterDirection.Input, -1);
                param.Add("@EmitionBenchMark", workOrderModel.EmitionBenchMark, DbType.String, ParameterDirection.Input, -1);
                param.Add("@YearOfManufacture", workOrderModel.YearOfManufacture, DbType.String, ParameterDirection.Input, -1);



                //param.Add("@BillDetailsInsert", DetailsDT);
                string result = "";
                using (var db = GetConnection())
                {
                    result = await db.ExecuteScalarAsync<string>("SaveWorkOrderByBranchType", param, null, null, CommandType.StoredProcedure);
                }
                //using (var db = GetConnection())
                //{
                //    if (workOrderModel.IsBooking)
                //    {
                //        string query = "Update WorkOrderBooking set WorkStaus='Booked',BookingJobNumber='" + result + "' where ID=" + workOrderModel.BookingID;
                //        var result1 = await db.ExecuteScalarAsync<int>(query);
                //    }


                //}
                return result.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                //   return ex.Message;
                throw;
            }
        }

        public async Task<IEnumerable<BranchWorkCountModel>> GetBranchWorkOrderCount(DateTime Today, int BranchID)
        {
            using (var db = GetConnection())
            {
                DynamicParameters param = new DynamicParameters();
                //<<<<<<< HEAD
                param.Add("@TodayDate", Today);
                param.Add("@BranchID", BranchID);
                var result = await db.QueryAsync<BranchWorkCountModel>("GetBranchOrderCount", param, null, null, CommandType.StoredProcedure);
                //=======
                //                param.Add("@FromDate", Parms.FromDate);
                //                param.Add("@ToDate", Parms.ToDate);
                //                var result = await db.QueryAsync<BranchWorkCountModel>("GetBranchOrderCount", param, null, null, CommandType.StoredProcedure);
                //>>>>>>> da8a027e1a6dc7a7cbfd99e04b4fa7b779736ff8
                return result;
            }
        }
        public async Task<BranchWorkTotalCountModel> GetTotalCountAndTodaysTotal(string BranchNatureType)
        {
            using (var db = GetConnection())
            {
                DynamicParameters param = new DynamicParameters();

                param.Add("@NatureType", BranchNatureType);
                var result = await db.QueryFirstOrDefaultAsync<BranchWorkTotalCountModel>("GetTotalCountAndTodaysTotal", param, null, null, CommandType.StoredProcedure);

                return result;
            }
        }

        public async Task<IEnumerable<BranchWorkCountModel>> GetBranchWorkOrderCount(string BranchType)
        {
            using (var db = GetConnection())
            {
                DynamicParameters param = new DynamicParameters();

                param.Add("@BranchType", BranchType);
                var result = await db.QueryAsync<BranchWorkCountModel>("GetBranchWorkOrderCount", param, null, null, CommandType.StoredProcedure);

                return result;
            }
        }
        public async Task<IEnumerable<BranchWorkCountModel>> GetSCList()
        {
            using (var db = GetConnection())
            {
                DynamicParameters param = new DynamicParameters();
                var result = await db.QueryAsync<BranchWorkCountModel>("GetSCList", null, null, null, CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<IEnumerable<ShopMaster>> GetShopNames()
        {
            string query = @"SELECT     Distinct ISNULL(ShopName,'') as ShopName from WorkOrderTable  Where IsActive=1";

            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<ShopMaster>(query);

                return result;
            }


        }
        public async Task<IEnumerable<ModelMaster>> GetPhoneModelNames(string BranchType)
        {
            string query = "";
            if (BranchType == "")
            {
                query = @"SELECT     Distinct ISNULL(ModelName,'') as ModelName,BranchType  from ModelNameTable Where IsActive=1";
            }
            else
            {
                query = @"SELECT     Distinct ISNULL(ModelName,'') as ModelName,BranchType  from ModelNameTable Where IsActive=1 AND BranchType='" + BranchType + "'";
            }
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<ModelMaster>(query);
                return result;
            }
        }

        public async Task<BranchValidationModel> GetBranchCredentials(BranchParms Params)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchID", Params.BranchID, DbType.Int32, ParameterDirection.Input, -1);
            using (var Connection = GetConnection())
            {
                var result = await Connection.QueryFirstOrDefaultAsync<BranchValidationModel>("GetBranchCredentials_Eldho", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<WorkDetailModelForSMS> UpdateWorkOrderStatusByBranchType(WorkOrderStatusParm workOrderModel)
        {

            try
            {
                if (workOrderModel == null) return null;

                string query = @"SELECT * from [WorkOrderTable] where ID=" + workOrderModel.ID;
                using (var Connection = GetConnection())
                {
                    var CurrentFieldData = await Connection.QueryFirstOrDefaultAsync<object>(query);

                    if (CurrentFieldData == null)
                        throw new DomainException(workOrderModel.ID + " is not found.");
                    float MaxServiceCost = 0;
                    float.TryParse(workOrderModel.MaxServiceCost, out MaxServiceCost);
                    float MinServiceCost = 0;
                    float.TryParse(workOrderModel.MinServiceCost, out MinServiceCost);
                    float ServiceCost = 0;
                    float.TryParse(workOrderModel.ServiceCost, out ServiceCost);
                    float FinalCost = 0;
                    float.TryParse(workOrderModel.FinalCost, out FinalCost);
                    float PartsCost = 0;
                    float.TryParse(workOrderModel.PartsCost, out PartsCost);
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@ID", Convert.ToInt32(workOrderModel.ID), DbType.Int32, ParameterDirection.Input, -1);
                    param.Add("@WorkStatus", workOrderModel.WorkStatus, DbType.String, ParameterDirection.Input, -1);

                    param.Add("@UpdatedOn", DateTime.Now, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@UpdatedBy", Convert.ToInt32(workOrderModel.CreatedBy), DbType.Int32, ParameterDirection.Input, -1);
                    param.Add("@WorkDescription", workOrderModel.WorkDescription, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@CustomerDescription", workOrderModel.CustomerDescription != null ? workOrderModel.CustomerDescription : workOrderModel.WorkDescription, DbType.String, ParameterDirection.Input, -1);

                    param.Add("@BranchID", Convert.ToInt32(workOrderModel.BranchID), DbType.Int32, ParameterDirection.Input, -1);
                    param.Add("@ServiceCost", ServiceCost, DbType.Double, ParameterDirection.Input, -1);
                    param.Add("@FinalCost", FinalCost, DbType.Double, ParameterDirection.Input, -1);
                    param.Add("@MinServiceCost", MinServiceCost, DbType.Double, ParameterDirection.Input, -1);
                    param.Add("@MaxServiceCost", MaxServiceCost, DbType.Double, ParameterDirection.Input, -1);
                    param.Add("@CollectedPerson", workOrderModel.CollectedPerson, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@CollectedPersonNo", workOrderModel.CollectedPersonNo, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@CurrentFieldData", JsonConvert.SerializeObject(CurrentFieldData), DbType.String, ParameterDirection.Input, -1);
                    param.Add("@TransferBranch", workOrderModel.TransferBranch, DbType.Int32, ParameterDirection.Input, -1);
                    param.Add("@TransferType", workOrderModel.TransferType, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@PartsCost", PartsCost, DbType.Double, ParameterDirection.Input, -1);
                    param.Add("@WarrantyData", workOrderModel.WarrantyData != null ? workOrderModel.WarrantyData : workOrderModel.WarrantyData, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@ApprovedAmount", workOrderModel.ApprovedAmount, DbType.Double, ParameterDirection.Input, -1);
                    param.Add("@Cost", workOrderModel.Cost, DbType.Double, ParameterDirection.Input, -1);
                    param.Add("@Payment", workOrderModel.Payment, DbType.Double, ParameterDirection.Input, -1);
                    param.Add("@Discount", workOrderModel.Discount, DbType.Double, ParameterDirection.Input, -1);
                    param.Add("@Balance", workOrderModel.Balance, DbType.Double, ParameterDirection.Input, -1);
                    param.Add("@ChangeOnly", workOrderModel.ChangeOnly, DbType.String, ParameterDirection.Input, -1);
                    WorkDetailModelForSMS result = await Connection.QueryFirstOrDefaultAsync<WorkDetailModelForSMS>("UpdateWorkOrderStatusByBranchType", param, null, null, CommandType.StoredProcedure);
                    dynamic row = CurrentFieldData;
                    // var workOrderNumber = row.WorkOrderNumber; // Access property
                    result.WorkDescription = row.WorkDescription;
                    result.CreatedOn = row.CreatedOn;
                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        public async Task<BranchCustomerCareForSMS> GetBranchCustomerCare(int parms)
        {
            try
            {
                string query = @"select ParentBranchContact as ContactNo,IsSMS,BranchName from BranchMaster where ID=" + parms;

                using (var db = GetConnection())
                {
                    var result = await db.QueryFirstOrDefaultAsync<BranchCustomerCareForSMS>(query);

                    return result;
                }

            }
            catch (Exception)
            {

                throw;
            }

        }
        public async Task<UserWiseVersionModel> GetUserStatus(int UserID)
        {
            using (var db = GetConnection())
            {
                DynamicParameters param = new DynamicParameters();
                param.Add("@UserId", UserID);
                var result = await db.QueryFirstOrDefaultAsync<UserWiseVersionModel>("GetUserStatus", param, null, null, CommandType.StoredProcedure);
                return result;
            }

        }


        public async Task<string> GetServicePayment(WorkOrderEditParms parms)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@WorkID", parms.WorkID);
            string query = @"select ServiceCost from ServicePayments where Comments !='Advance' and WorkOrderID=@WorkID";

            using (var db = GetConnection())
            {
                var result = await db.QueryFirstOrDefaultAsync<string>(query, param);


                return result != null ? result.ToString() : "0";

            }


        }
        public async Task<IEnumerable<WorkOrderEditDTO>> GetWorkOrderBYID(WorkOrderEditParms parms)
        {
            UserWiseVersionModel userStatus = await GetUserStatus(parms.UserID);
            if (userStatus.UserActvieStatus)
            {

                string query = @"SELECT dbo.WorkOrderTable.Manufacture,dbo.WorkOrderTable.IsTransfered,dbo.WorkOrderTable.BranchID,(Select Top 1 ISSMS from branchmaster where id=dbo.WorkOrderTable.BranchID) as ISSMS,dbo.WorkOrderTable.AmountOnReopen,dbo.WorkOrderTable.WarrantyData,dbo.WorkOrderTable.DeviceImage, dbo.WorkOrderTable.AdvanceServiceCost,
                         (select top 1 Passcode from LedgerLogin where BillID=dbo.WorkOrderTable.ID) as PassCode,dbo.WorkOrderTable.MinServiceCost, dbo.WorkOrderTable.MaxServiceCost,dbo.WorkOrderTable.ServiceCost, dbo.WorkOrderTable.PartsCost,
                         dbo.WorkOrderTable.Accessories, dbo.WorkOrderTable.ShopName,(select top 1 ContactNo from branchmaster where id=dbo.WorkOrderTable.BranchID and dbo.WorkOrderTable.BranchID!=dbo.WorkOrderTable.ForCompany) as ShopContact,dbo.WorkOrderTable.ContactPerson, 
                         dbo.WorkOrderTable.ContactAddress, dbo.WorkOrderTable.IMEI,(select SalesPOSUserID from ShopMaster where id =(select top 1 ShopID from BranchMaster where id=dbo.WorkOrderTable.BranchID)) as SalesPOSUserID,
                         ISNULL(dbo.WorkOrderTable.DeliveredDate,dbo.WorkOrderTable.DeliveryDate) as DeliveryDate, dbo.WorkOrderTable.ContactNo, 
                         dbo.WorkOrderTable.WorkCode, dbo.WorkOrderTable.ID, dbo.WorkOrderTable.Pattern,
                         dbo.WorkOrderTable.EmailID, dbo.WorkOrderTable.ModelName,
                         dbo.WorkOrderTable.CreatedOn,dbo.WorkOrderTable.PartialPayment,dbo.WorkOrderTable.PaymentStatus,
                         dbo.WorkOrderTable.AssignedUser,dbo.WorkOrderTable.AssignedUserID,dbo.WorkOrderTable.DeviceType,
                         (SELECT REPLACE(REPLACE(REPLACE(dbo.WorkOrderTable.WorkDescription, '""', ''), '[', ''), ']', '') AS Expr1) AS WorkDescription, dbo.WorkOrderTable.WorkStatus, dbo.WorkOrderTrack.ServiceDescription, 
                         dbo.WorkOrderTrack.CustomerDescription, dbo.WorkOrderTrack.WorkStatus AS TrackStatus,
                         dbo.WorkOrderTrack.CreatedOn AS TrackDate, dbo.StaffMaster.Name AS Username,dbo.WorkOrderTable.InternalWorkCode,dbo.WorkOrderTable.SalesPosOrderId,dbo.WorkOrderTable.SalesPosSummary
                         FROM dbo.StaffMaster RIGHT OUTER JOIN

                         dbo.WorkOrderTrack ON dbo.StaffMaster.ID = dbo.WorkOrderTrack.CreatedBy LEFT OUTER JOIN
                         dbo.WorkOrderTable ON dbo.WorkOrderTrack.WorkID = dbo.WorkOrderTable.ID 
                         WHERE (dbo.WorkOrderTable.ID = " + parms.WorkID + ");SELECT top 1 [ApprovedAmount],[Cost],[Payment],[Discount],[Balance] FROM [dbo].[Payment_Flow_Sharjah_Cus] where workid=" + parms.WorkID + ";";




                using (var db = GetConnection())
                {
                    using (var multi = await db.QueryMultipleAsync(query))
                    {
                        var result = await multi.ReadAsync<WorkOrderEditDTO>();
                        var payment = await multi.ReadFirstOrDefaultAsync<PaymentFlowModel>();
                        if (payment != null)
                        {

                            result.FirstOrDefault().ApprovedAmount = payment.ApprovedAmount;
                            result.FirstOrDefault().Payment = payment.Payment;
                            result.FirstOrDefault().Cost = payment.Cost;
                            result.FirstOrDefault().Discount = payment.Discount;
                            result.FirstOrDefault().Balance = payment.Balance;
                        }

                        return result;
                    }
                }
            }
            else
            {
                throw new ArgumentNullException("Anonymous User", "User has no access");
            }
        }

        public async Task<WorkOrderEditDTO> GetWorkOrderWithoutTrackBYID(int workId)
        {


            string query = @"SELECT dbo.WorkOrderTable.Manufacture,dbo.WorkOrderTable.IsTransfered,dbo.WorkOrderTable.BranchID,dbo.WorkOrderTable.CompletedDate,dbo.WorkOrderTable.ForCompany,dbo.WorkOrderTable.DeliveredDate,(Select Top 1 ISSMS from branchmaster where id=dbo.WorkOrderTable.BranchID) as ISSMS,dbo.WorkOrderTable.AmountOnReopen,dbo.WorkOrderTable.WarrantyData,dbo.WorkOrderTable.DeviceImage, dbo.WorkOrderTable.AdvanceServiceCost,
                         (select top 1 Passcode from LedgerLogin where BillID=dbo.WorkOrderTable.ID) as PassCode,dbo.WorkOrderTable.MinServiceCost, dbo.WorkOrderTable.MaxServiceCost,dbo.WorkOrderTable.ServiceCost, dbo.WorkOrderTable.PartsCost,
                         dbo.WorkOrderTable.Accessories, dbo.WorkOrderTable.ShopName,(select top 1 ContactNo from branchmaster where id=dbo.WorkOrderTable.BranchID and dbo.WorkOrderTable.BranchID!=dbo.WorkOrderTable.ForCompany) as ShopContact,dbo.WorkOrderTable.ContactPerson, 
                         dbo.WorkOrderTable.ContactAddress, dbo.WorkOrderTable.IMEI,(select SalesPOSUserID from ShopMaster where id =(select top 1 ShopID from BranchMaster where id=dbo.WorkOrderTable.BranchID)) as SalesPOSUserID,
                         ISNULL(dbo.WorkOrderTable.DeliveredDate,dbo.WorkOrderTable.DeliveryDate) as DeliveryDate, dbo.WorkOrderTable.ContactNo, 
                         dbo.WorkOrderTable.WorkCode, dbo.WorkOrderTable.ID, dbo.WorkOrderTable.Pattern,
                         dbo.WorkOrderTable.EmailID, dbo.WorkOrderTable.ModelName,
                         dbo.WorkOrderTable.CreatedOn,dbo.WorkOrderTable.PartialPayment,dbo.WorkOrderTable.PaymentStatus,
                         dbo.WorkOrderTable.AssignedUser,dbo.WorkOrderTable.AssignedUserID,dbo.WorkOrderTable.DeviceType,
                         (SELECT REPLACE(REPLACE(REPLACE(dbo.WorkOrderTable.WorkDescription, '""', ''), '[', ''), ']', '') AS Expr1) AS WorkDescription, dbo.WorkOrderTable.WorkStatus, dbo.WorkOrderTrack.ServiceDescription, 
                         dbo.WorkOrderTrack.CustomerDescription, dbo.WorkOrderTrack.WorkStatus AS TrackStatus,
                         dbo.WorkOrderTrack.CreatedOn AS TrackDate, dbo.StaffMaster.Name AS Username,dbo.WorkOrderTable.InternalWorkCode,dbo.WorkOrderTable.SalesPosOrderId,dbo.WorkOrderTable.SalesPosSummary
                         FROM dbo.StaffMaster RIGHT OUTER JOIN

                         dbo.WorkOrderTrack ON dbo.StaffMaster.ID = dbo.WorkOrderTrack.CreatedBy LEFT OUTER JOIN
                         dbo.WorkOrderTable ON dbo.WorkOrderTrack.WorkID = dbo.WorkOrderTable.ID 
                         WHERE (dbo.WorkOrderTable.ID = " + workId + ");";




            using (var db = GetConnection())
            {
                var result = await db.QueryFirstOrDefaultAsync<WorkOrderEditDTO>(query);
                return result;
            }

        }


        public async Task<IEnumerable<WorkOrderModel>> GetWorkOrders(SearchParms parms)
        {
            parms.FixUp();
            // ,dbo.WorkOrderTable.ApprovedAmount,dbo.WorkOrderTable.Cost,dbo.WorkOrderTable.Payment,dbo.WorkOrderTable.Discount,dbo.WorkOrderTable.Balance
            string query = @"SELECT ISNULL(dbo.WorkOrderTable.Manufacture ,'')+ ' ' + ISNULL(dbo.WorkOrderTable.ModelName,'') AS Manufacture, dbo.WorkOrderTable.WorkCode, dbo.WorkOrderTable.ShopName, 
            dbo.WorkOrderTable.MaxServiceCost,dbo.WorkOrderTable.CompletedDate,dbo.WorkOrderTable.ForCompany,dbo.WorkOrderTable.DeliveredDate,dbo.WorkOrderTable.SalesPosOrderId,dbo.WorkOrderTable.ServiceCost,dbo.WorkOrderTable.PartsCost,dbo.WorkOrderTable.EmitionBenchMark,dbo.WorkOrderTable.YearOfManufacture,dbo.WorkOrderTable.ReminderDate,
            dbo.WorkOrderTable.DeviceType, dbo.WorkOrderTable.ID, dbo.WorkOrderTable.IMEI, dbo.WorkOrderTable.BranchID, dbo.WorkOrderTable.ModelName,(SELECT REPLACE(REPLACE(REPLACE(dbo.WorkOrderTable.WorkDescription, '""', ''), '[', ''), ']', '') AS Expr1) AS WorkDescription,
            dbo.WorkOrderTable.WorkStatus,dbo.WorkOrderTable.ExtraValues,dbo.WorkOrderTable.CreatedOn, ISNULL(dbo.WorkOrderTable.DeliveredDate,dbo.WorkOrderTable.DeliveryDate) as DeliveryDate,
            ISNULL(dbo.WorkOrderTable.ContactPerson,'') + ' : ' +ISNULL(dbo.WorkOrderTable.ContactNo,'') AS ContactPerson, dbo.WorkOrderTable.StatusColour,dbo.WorkOrderTable.UpdatedOn AS LastChangedDate,
            dbo.WorkOrderTable.DeviceType, dbo.WorkOrderTable.PaymentStatus, dbo.WorkOrderTable.PartialPayment, dbo.WorkOrderTable.AssignedUser,dbo.WorkOrderTable.AssignedUserID,
            (select top 1  BranchName from BranchMaster where ID= dbo.workordertable.TransferBranch) as TransferBranch,dbo.workordertable.TransferBranch as TransferBranchID,dbo.workordertable.InternalWorkCode
            FROM dbo.WorkOrderTable WHERE  dbo.WorkOrderTable.IsActive=1  AND (dbo.WorkOrderTable.DeviceType like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.AssignedUser like '%" + parms.KeyWord + "%'" +
            " OR dbo.WorkOrderTable.Manufacture like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.WorkCode like '%" + parms.KeyWord + "%' " +
            " OR dbo.WorkOrderTable.InternalWorkCode like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ModelName like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ContactPerson like '%" + parms.KeyWord + "%' " +
            " OR dbo.WorkOrderTable.ShopName like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.IMEI like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.WorkDescription like '%" + parms.KeyWord + "%' " +
            " OR dbo.WorkOrderTable.WorkStatus like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ContactNo like '%" + parms.KeyWord + "%')";




            if (parms.CustomerType == "shop")
            {
                query += " AND dbo.WorkOrderTable.ForCompany!=dbo.WorkOrderTable.BranchID";
            }
            else if (parms.CustomerType == "direct")
            {
                query += " AND dbo.WorkOrderTable.ForCompany=dbo.WorkOrderTable.BranchID";
            }

            if (parms.ShopID > 0)
            {
                //query += " AND dbo.WorkOrderTable.BranchID = " + parms.ShopID;
                query += " AND (dbo.WorkOrderTable.BranchID=" + parms.ShopID + " OR dbo.WorkOrderTable.TransferBranch=" + parms.BranchID + ")";
            }
            else
            {
                query += " AND (dbo.WorkOrderTable.BranchID=" + parms.BranchID + " OR dbo.WorkOrderTable.ForCompany=" + parms.BranchID + " OR dbo.WorkOrderTable.TransferBranch=" + parms.BranchID + ")";
            }
            //  string assignedUser = "";
            if (parms.CombineAssignedUserWithSearch && parms.CreatedUser > 0 && parms.AssignedUser > 0)
            {
                query += " AND ((dbo.WorkOrderTable.CreatedBy = " + parms.CreatedUser + ") OR " +
                    "  (dbo.WorkOrderTable.AssignedUserID = " + parms.AssignedUser + " ))";
            }
            else
            {
                if (parms.CreatedUser > 0)
                {
                    query += " AND (dbo.WorkOrderTable.CreatedBy = " + parms.CreatedUser + ")";
                }
                if (parms.AssignedUser > 0)
                {
                    query += " AND (dbo.WorkOrderTable.AssignedUserID = " + parms.AssignedUser + " )";
                }
            }
            if (!string.IsNullOrEmpty(parms.UserAvailableStatuses))
            {
                query += " AND  (WorkStatus in (select tuple from dbo.split_string('" + parms.UserAvailableStatuses + "',',')))";
            }
            //if (parms.AssignedUser > 0)
            //{
            //    assignedUser = " AND (dbo.WorkOrderTable.AssignedUserID = " + parms.AssignedUser + " )";
            //}
            //if (parms.CreatedUser>0)
            //{
            //    assignedUser = " AND (dbo.WorkOrderTable.CreatedBy = " + parms.CreatedUser +")";

            //}
            //if (parms.CreatedUser > 0 && parms.AssignedUser > 0)
            //{
            //    assignedUser = " AND (dbo.WorkOrderTable.CreatedBy = " + parms.CreatedUser + " or dbo.WorkOrderTable.UpdatedBy =" + parms.CreatedUser + " or dbo.WorkOrderTable.AssignedUserID = " + parms.AssignedUser + ")";
            //}
            //query += assignedUser;
            if (!string.IsNullOrEmpty(parms.StatusListForFilter))
            {
                query += " AND  (LOWER(dbo.WorkOrderTable.WorkStatus) in (select tuple from dbo.split_string('" + parms.StatusListForFilter + "',',')))";
            }
            else if (!string.IsNullOrEmpty(parms.StatusType) && parms.StatusType != "All")
            {
                query += " AND LOWER(dbo.WorkOrderTable.WorkStatus)='" + parms.StatusType.ToLower() + "'";
            }
            if (Convert.ToBoolean(parms.IsDateChecked))

            {
                string dateFilter = "";
                if (string.IsNullOrEmpty(parms.DateType))

                {
                    dateFilter = "CreatedOn";
                }
                else
                    dateFilter = parms.DateType;
                query += " AND (CONVERT(DATE, dbo.WorkOrderTable." + dateFilter + ") between CONVERT(DATE, '" + Convert.ToDateTime(parms.FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(parms.ToDate).AddDays(1).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";
            }
            if (Convert.ToBoolean(parms.FilterByReminderDate))
            {
                query += " AND (CONVERT(DATE, dbo.WorkOrderTable.ReminderDate) between CONVERT(DATE, '" + Convert.ToDateTime(parms.FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(parms.ToDate).AddDays(1).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";
                if (Convert.ToBoolean(parms.IsSentReminder))
                {
                    query += " AND dbo.WorkOrderTable.SentReminder=1";
                }
                else
                {
                    query += " AND dbo.WorkOrderTable.SentReminder=0";
                }
            }
            if (parms.StatusType != "All")
            {

                query += " ORDER BY dbo.WorkOrderTable.UpdatedOn Desc";
            }
            else
            {
                query += " ORDER BY dbo.WorkOrderTable.CreatedOn Desc";
            }
                query += " OFFSET " + parms.Skip + " ROWS";
            query += " FETCH NEXT " + parms.Take + " ROWS ONLY;";



            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<WorkOrderModel>(query);
                //if (!string.IsNullOrEmpty(parms.UserAvailableStatuses))
                //{
                //    result = result.ToList().Where(e => (parms.UserAvailableStatuses.Split(",").Contains(e.WorkStatus)));
                //}
                return result;
            }
        }
        public async Task<IEnumerable<WorkOrderModel>> GetWorkOrders(CheckDateParam parms)
        {
            parms.FixUp();
            string query = @"SELECT        ISNULL(dbo.WorkOrderTable.Manufacture,'') + ' ' + ISNULL(dbo.WorkOrderTable.ModelName,'') + ' - ' + dbo.WorkOrderTable.WorkCode AS Manufacture, dbo.WorkOrderTable.WorkCode, dbo.WorkOrderTable.ShopName, 
                         dbo.WorkOrderTable.MaxServiceCost,dbo.WorkOrderTable.ServiceCost,dbo.WorkOrderTable.PartsCost, dbo.WorkOrderTable.DeviceType, dbo.WorkOrderTable.ID, dbo.WorkOrderTable.IMEI, dbo.WorkOrderTable.BranchID, dbo.WorkOrderTable.ModelName,
                             (SELECT        REPLACE(REPLACE(REPLACE(dbo.WorkOrderTable.WorkDescription, '""', ''), '[', ''), ']', '') AS Expr1) AS WorkDescription, dbo.WorkOrderTable.WorkStatus, dbo.WorkOrderTable.ExtraValues, 
                         dbo.WorkOrderTable.CreatedOn, ISNULL(dbo.WorkOrderTable.DeliveredDate,dbo.WorkOrderTable.DeliveryDate) as DeliveryDate, ISNULL(dbo.WorkOrderTable.ContactPerson,'') + ' : ' + ISNULL(dbo.WorkOrderTable.ContactNo,'') AS ContactPerson, dbo.WorkOrderTable.StatusColour, 
                         dbo.WorkOrderTable.UpdatedOn AS LastChangedDate,dbo.WorkOrderTable.DeviceType, dbo.WorkOrderTable.PaymentStatus, dbo.WorkOrderTable.PartialPayment, dbo.WorkOrderTable.AssignedUser,dbo.WorkOrderTable.AssignedUserID
                    ,(select top 1  BranchName from BranchMaster where ID= dbo.workordertable.TransferBranch) as TransferBranch,dbo.workordertable.TransferBranch as TransferBranchID,dbo.workordertable.InternalWorkCode
                    
                    FROM            dbo.WorkOrderTable WHERE  dbo.WorkOrderTable.IsActive=1";

            query += "AND (dbo.WorkOrderTable.BranchID=" + parms.BranchID + " OR dbo.WorkOrderTable.ForCompany=" + parms.BranchID + " OR dbo.WorkOrderTable.TransferBranch=" + parms.BranchID + ")";




            query += " AND (CONVERT(DATE, dbo.WorkOrderTable.UpdatedOn) > CONVERT(DATE, '" + Convert.ToDateTime(parms.CheckDate).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";


            query += " ORDER BY dbo.WorkOrderTable.CreatedOn Desc";
            query += " OFFSET " + parms.Skip + "ROWS";
            query += " FETCH NEXT " + parms.Take + " ROWS ONLY;";



            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<WorkOrderModel>(query);
                return result;
            }
        }
        public async Task<IEnumerable<WorkOrderPaymentModel>> GetWorkOrdersWithPayment(SearchParms parms)
        {
            parms.FixUp();
            // ,dbo.WorkOrderTable.ApprovedAmount,dbo.WorkOrderTable.Cost,dbo.WorkOrderTable.Payment,dbo.WorkOrderTable.Discount,dbo.WorkOrderTable.Balance
            string query = @"SELECT        ISNULL(dbo.WorkOrderTable.Manufacture, '') + ' ' + ISNULL(dbo.WorkOrderTable.ModelName, '') AS Manufacture, dbo.WorkOrderTable.WorkCode, dbo.WorkOrderTable.ShopName,(select top 1 ContactNo from branchmaster where id=dbo.workordertable.BranchID) as ShopContact, dbo.WorkOrderTable.ModelName,
                             (SELECT        REPLACE(REPLACE(REPLACE(dbo.WorkOrderTable.WorkDescription, '""', ''), '[', ''), ']', '') AS Expr1) AS WorkDescription, dbo.WorkOrderTable.WorkStatus, dbo.WorkOrderTable.ExtraValues,dbo.WorkOrderTable.ContactPerson,dbo.WorkOrderTable.ContactNo,
                         ISNULL(dbo.WorkOrderTable.DeliveredDate,dbo.WorkOrderTable.DeliveryDate) as DeliveryDate,dbo.WorkOrderTable.CreatedOn,dbo.WorkOrderTable.ID,dbo.WorkOrderTable.PartsCost,dbo.WorkOrderTable.StatusColour, dbo.WorkOrderTable.InternalWorkCode, dbo.Payment_Flow_Sharjah_Cus.ApprovedAmount, dbo.Payment_Flow_Sharjah_Cus.Cost, dbo.Payment_Flow_Sharjah_Cus.Payment, 
                         dbo.Payment_Flow_Sharjah_Cus.Discount, dbo.Payment_Flow_Sharjah_Cus.Balance
                         FROM            dbo.WorkOrderTable LEFT OUTER JOIN
                         dbo.Payment_Flow_Sharjah_Cus ON dbo.WorkOrderTable.ID = dbo.Payment_Flow_Sharjah_Cus.WorkID WHERE  dbo.WorkOrderTable.IsActive=1  AND (dbo.WorkOrderTable.Manufacture like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.WorkCode like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ModelName like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ContactPerson like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ShopName like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.IMEI like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.WorkDescription like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.WorkStatus like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ContactNo like '%" + parms.KeyWord + "%')";
            if (parms.ShopID > 0)
            {
                //query += " AND dbo.WorkOrderTable.BranchID = " + parms.ShopID;
                query += "AND (dbo.WorkOrderTable.BranchID=" + parms.ShopID + " OR dbo.WorkOrderTable.TransferBranch=" + parms.BranchID + ")";
            }
            else
            {
                query += "AND (dbo.WorkOrderTable.BranchID=" + parms.BranchID + " OR dbo.WorkOrderTable.ForCompany=" + parms.BranchID + " OR dbo.WorkOrderTable.TransferBranch=" + parms.BranchID + ")";
            }
            if (parms.CreatedUser > 0)
            {
                query += " AND (dbo.WorkOrderTable.CreatedBy = " + parms.CreatedUser + " or dbo.WorkOrderTable.UpdatedBy =" + parms.CreatedUser + ")";
            }
            if (parms.AssignedUser > 0)
            {
                query += " AND (dbo.WorkOrderTable.AssignedUserID = " + parms.AssignedUser + " )";
            }
            if (parms.StatusType != "All")
            {
                query += " AND LOWER(dbo.WorkOrderTable.WorkStatus)='" + parms.StatusType.ToLower() + "'";
            }
            if (Convert.ToBoolean(parms.IsDateChecked))
            {
                query += " AND (CONVERT(DATE, dbo.WorkOrderTable.CreatedOn) between CONVERT(DATE, '" + Convert.ToDateTime(parms.FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(parms.ToDate).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";
            }
            if (parms.PaymentType.ToLower() == "paid")
            {
                query += " AND (dbo.Payment_Flow_Sharjah_Cus.Balance <= 0)";

            }
            else if (parms.PaymentType.ToLower() == "not paid")
            {
                query += " AND (dbo.Payment_Flow_Sharjah_Cus.Balance > 0)";
            }

            query += " ORDER BY dbo.WorkOrderTable.CreatedOn Desc";
            query += " OFFSET " + parms.Skip + "ROWS";
            query += " FETCH NEXT " + parms.Take + " ROWS ONLY;";



            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<WorkOrderPaymentModel>(query);
                return result;
            }
        }

        public async Task<DeviceTypeModel> GetUserWiseAppVersion(int UserID)
        {
            string query = @"select top 1  ISnull(IOSVersion,AndroidVersion) as AppVersion,DeviceType from RegisteredDevices where UserID=" + UserID + " Order by id desc";

            using (var db = GetConnection())
            {
                DeviceTypeModel result = await db.QueryFirstOrDefaultAsync<DeviceTypeModel>(query);

                return result;
            }


        }
        public async Task<int> GetWorkOrdersTotalCountWithPayment(SearchParms parms)
        {
            parms.FixUp();
            string query = @"SELECT      Count(dbo.WorkOrderTable.ID)
FROM            dbo.WorkOrderTable LEFT OUTER JOIN
                         dbo.Payment_Flow_Sharjah_Cus ON dbo.WorkOrderTable.ID = dbo.Payment_Flow_Sharjah_Cus.WorkID WHERE  dbo.WorkOrderTable.IsActive=1  AND (dbo.WorkOrderTable.Manufacture like '%" + parms.KeyWord + "%' " +
                         "OR dbo.WorkOrderTable.WorkCode like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ModelName like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ContactPerson like '%" + parms.KeyWord + "%' OR" +
                         " dbo.WorkOrderTable.ShopName like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.IMEI like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.WorkDescription like '%" + parms.KeyWord + "%' OR " +
                         "dbo.WorkOrderTable.WorkStatus like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ContactNo like '%" + parms.KeyWord + "%')";
            //if (parms.ShopID > 0)
            //{
            //    query += " AND dbo.WorkOrderTable.BranchID = " + parms.ShopID;
            //}
            if (parms.ShopID > 0)
            {
                //query += " AND dbo.WorkOrderTable.BranchID = " + parms.ShopID;
                query += " AND (dbo.WorkOrderTable.BranchID=" + parms.ShopID + " OR dbo.WorkOrderTable.TransferBranch=" + parms.BranchID + ")";
            }
            else
            {
                query += " AND (dbo.WorkOrderTable.BranchID=" + parms.BranchID + " OR dbo.WorkOrderTable.ForCompany=" + parms.BranchID + " OR dbo.WorkOrderTable.TransferBranch=" + parms.BranchID + ")";
            }
            if (parms.CreatedUser > 0)
            {
                query += " AND (dbo.WorkOrderTable.CreatedBy = " + parms.CreatedUser + " or dbo.WorkOrderTable.UpdatedBy =" + parms.CreatedUser + ")";
            }
            if (parms.AssignedUser > 0)
            {
                query += " AND (dbo.WorkOrderTable.AssignedUserID = " + parms.AssignedUser + " )";
            }
            if (parms.StatusType != "All")
            {
                query += " AND LOWER(dbo.WorkOrderTable.WorkStatus)='" + parms.StatusType.ToLower() + "'";
            }
            if (Convert.ToBoolean(parms.IsDateChecked))
            {
                query += " AND (CONVERT(DATE, dbo.WorkOrderTable.CreatedOn) between CONVERT(DATE, '" + Convert.ToDateTime(parms.FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(parms.ToDate).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";
            }
            if (parms.PaymentType != null || parms.PaymentType != "")
            {
                if (parms.PaymentType.ToLower() == "paid")
                {
                    query += " AND (dbo.Payment_Flow_Sharjah_Cus.Balance <= 0)";

                }
                else if (parms.PaymentType.ToLower() == "not paid")
                {
                    query += " AND (dbo.Payment_Flow_Sharjah_Cus.Balance > 0)";
                }
            }
            // query += " ORDER BY CreatedOn Desc";
            //  query += " OFFSET " + parms.Skip + "ROWS";
            //  query += " FETCH NEXT " + parms.Take + " ROWS ONLY;";



            using (var db = GetConnection())
            {
                var result = await db.QueryFirstOrDefaultAsync<int>(query);
                return result;
            }
        }

        public async Task<int> GetWorkOrdersTotalCount(CheckDateParam parms)
        {
            parms.FixUp();
            string query = @"SELECT  Count(ID)  FROM  dbo.WorkOrderTable WHERE dbo.WorkOrderTable.IsActive=1 AND (dbo.WorkOrderTable.BranchID=" + parms.BranchID + " OR dbo.WorkOrderTable.ForCompany=" + parms.BranchID + " OR dbo.WorkOrderTable.TransferBranch = " + parms.BranchID + ")";


            query += " AND (CONVERT(DATE, UpdatedOn) > CONVERT(DATE, '" + Convert.ToDateTime(parms.CheckDate).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";


            // query += " ORDER BY CreatedOn Desc";
            //  query += " OFFSET " + parms.Skip + "ROWS";
            //  query += " FETCH NEXT " + parms.Take + " ROWS ONLY;";



            using (var db = GetConnection())
            {
                var result = await db.QueryFirstOrDefaultAsync<int>(query);
                return result;
            }
        }
        public async Task<int> GetWorkOrdersTotalCount(SearchParms parms)
        {
            parms.FixUp();
            string query = @"SELECT  Count(ID)  FROM  dbo.WorkOrderTable WHERE dbo.WorkOrderTable.IsActive=1 AND 
             (dbo.WorkOrderTable.DeviceType like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.AssignedUser like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.Manufacture like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.WorkCode like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.InternalWorkCode like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ModelName like '%" + parms.KeyWord + "%' OR" +
             " dbo.WorkOrderTable.ContactPerson like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ShopName like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.IMEI like '%" + parms.KeyWord + "%' OR " +
             "dbo.WorkOrderTable.WorkDescription like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.WorkStatus like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ContactNo like '%" + parms.KeyWord + "%')";
            //if (parms.ShopID > 0)
            //{
            //    query += " AND dbo.WorkOrderTable.BranchID = " + parms.ShopID;
            //}

            if (parms.CustomerType == "shop")
            {
                query += " AND dbo.WorkOrderTable.ForCompany!=dbo.WorkOrderTable.BranchID";
            }
            else if (parms.CustomerType == "direct")
            {
                query += " AND dbo.WorkOrderTable.ForCompany=dbo.WorkOrderTable.BranchID";
            }
            if (parms.ShopID > 0)
            {
                //query += " AND dbo.WorkOrderTable.BranchID = " + parms.ShopID;
                query += " AND (dbo.WorkOrderTable.BranchID=" + parms.ShopID + " OR dbo.WorkOrderTable.TransferBranch=" + parms.BranchID + ")";
            }
            else
            {
                query += " AND (dbo.WorkOrderTable.BranchID=" + parms.BranchID + " OR dbo.WorkOrderTable.ForCompany=" + parms.BranchID + " OR dbo.WorkOrderTable.TransferBranch=" + parms.BranchID + ")";
            }
            if (parms.CombineAssignedUserWithSearch && parms.CreatedUser > 0 && parms.AssignedUser > 0)
            {
                query += " AND ((dbo.WorkOrderTable.CreatedBy = " + parms.CreatedUser + ") OR " +
                    "  (dbo.WorkOrderTable.AssignedUserID = " + parms.AssignedUser + " ))";
            }
            else
            {
                if (parms.CreatedUser > 0)
                {
                    query += " AND (dbo.WorkOrderTable.CreatedBy = " + parms.CreatedUser + ")";
                }
                if (parms.AssignedUser > 0)
                {
                    query += " AND (dbo.WorkOrderTable.AssignedUserID = " + parms.AssignedUser + " )";
                }
            }
            if (!string.IsNullOrEmpty(parms.UserAvailableStatuses))
            {
                query += " AND  (WorkStatus in (select tuple from dbo.split_string('" + parms.UserAvailableStatuses + "',',')))";
            }
            //if (parms.CreatedUser > 0)
            //{
            //    query += " AND (dbo.WorkOrderTable.CreatedBy = " + parms.CreatedUser + " or dbo.WorkOrderTable.UpdatedBy =" + parms.CreatedUser + ")";
            //}
            //if (parms.AssignedUser > 0)
            //{
            //    query += " AND (dbo.WorkOrderTable.AssignedUserID = " + parms.AssignedUser + " )";
            //}

            if (!string.IsNullOrEmpty(parms.StatusListForFilter))
            {
                query += " AND  (LOWER(dbo.WorkOrderTable.WorkStatus) in (select tuple from dbo.split_string('" + parms.StatusListForFilter + "',',')))";
            }
            else if (parms.StatusType != "All")
            {
                query += " AND LOWER(dbo.WorkOrderTable.WorkStatus)='" + parms.StatusType.ToLower() + "'";
            }
            if (Convert.ToBoolean(parms.IsDateChecked))

            {
                string dateFilter = "";
                if (string.IsNullOrEmpty(parms.DateType))

                {
                    dateFilter = "CreatedOn";
                }
                else
                    dateFilter = parms.DateType;
                query += " AND (CONVERT(DATE, dbo.WorkOrderTable." + dateFilter + ") between CONVERT(DATE, '" + Convert.ToDateTime(parms.FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(parms.ToDate).AddDays(1).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";
            }
            if (Convert.ToBoolean(parms.FilterByReminderDate))
            {
                query += " AND (CONVERT(DATE, dbo.WorkOrderTable.ReminderDate) between CONVERT(DATE, '" + Convert.ToDateTime(parms.FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(parms.ToDate).AddDays(1).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";
                if (Convert.ToBoolean(parms.IsSentReminder))
                {
                    query += " AND dbo.WorkOrderTable.SentReminder=1";
                }
                else
                {
                    query += " AND dbo.WorkOrderTable.SentReminder=0";
                }
            }
            // query += " ORDER BY CreatedOn Desc";
            //  query += " OFFSET " + parms.Skip + "ROWS";
            //  query += " FETCH NEXT " + parms.Take + " ROWS ONLY;";



            using (var db = GetConnection())
            {
                var result = await db.QueryFirstOrDefaultAsync<int>(query);
                return result;
            }
        }

        public async Task<bool> GetOfflineStatus(int UserID)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@UserID", UserID);
            string query = @"select ISNULL(IsOffline,'false') as IsOffline from staffmaster where ID=@UserID";

            using (var db = GetConnection())
            {
                return await db.QueryFirstOrDefaultAsync<bool>(query, param);
            }
        }

        public async Task<string> UpdatePrintSettings(PrintSettingUpdateModel parms)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchID", parms.BranchId);
            string query = @"update BranchMaster set PrintEnabled='"+parms.EnabledPrint+"', PrintSettings=N'" + parms.PrintSettings+"' where id=@BranchID";

            using (var db = GetConnection())
            {
                var result = await db.ExecuteAsync(query, param);


                return GeneralDTO.SuccessMessage;

            }



        }
        public async Task<PrintEnabledSettings> GetPrinterSettings(BranchParms parms)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchID", parms.BranchID);
            string query = @"select ISNULL(PrintSettings,'') as PrintSettings,ISNULL(PrintEnabled,0) as PrintEnabled from BranchMaster where id=@BranchID";

            using (var db = GetConnection())
            {
                var result = await db.QueryFirstOrDefaultAsync<PrintEnabledSettings>(query, param);


                return result;

            }


        }
        public async Task<IEnumerable<StatusCountModel>> GetWorkOrderCount(SearchParms parms)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@FromDate", parms.FromDate, DbType.DateTime, ParameterDirection.Input, -1);
            param.Add("@ToDate", parms.ToDate, DbType.DateTime, ParameterDirection.Input, -1);
            if (parms.ShopID > 0)
                param.Add("@BranchID", parms.ShopID, DbType.Int32, ParameterDirection.Input, -1);
            else
                param.Add("@BranchID", parms.BranchID, DbType.Int32, ParameterDirection.Input, -1);
            // param.Add("@User", parms.CreatedUser, DbType.Int32, ParameterDirection.Input, -1);
            //param.Add("@ShopID", parms.ShopID, DbType.Int32, ParameterDirection.Input, -1);
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<StatusCountModel>("GetWorkOrderCount", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<IEnumerable<StatusCountModel>> GetWorkOrderCountByUser(SearchParms parms)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@FromDate", parms.FromDate, DbType.DateTime, ParameterDirection.Input, -1);
            param.Add("@ToDate", parms.ToDate, DbType.DateTime, ParameterDirection.Input, -1);
            if (parms.ShopID > 0)
                param.Add("@BranchID", parms.ShopID, DbType.Int32, ParameterDirection.Input, -1);
            else
                param.Add("@BranchID", parms.BranchID, DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@AssignedBy", parms.AssignedUser, DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@CreatedBy", parms.CreatedUser, DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@UserAvailableStatuses", parms.UserAvailableStatuses, DbType.String, ParameterDirection.Input, -1);
            param.Add("@CombineAssignedUserWithSearch", parms.CombineAssignedUserWithSearch, DbType.Boolean, ParameterDirection.Input, -1);
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<StatusCountModel>("GetWorkOrderCountByUser", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<IEnumerable<TodayUpdatesModel>> GetTodayUpdates(TodayUpdatesParam parms)
        {

            string query = @"SELECT        dbo.WorkOrderTrack.ID, dbo.WorkOrderTable.Manufacture,dbo.WorkOrderTable.StatusColour, dbo.WorkOrderTable.ModelName, dbo.WorkOrderTable.WorkCode, dbo.WorkOrderTable.UpdatedOn, dbo.WorkOrderTrack.ServiceDescription, dbo.WorkOrderTrack.WorkStatus
              FROM            dbo.WorkOrderTable LEFT OUTER JOIN
              dbo.WorkOrderTrack ON dbo.WorkOrderTable.ID = dbo.WorkOrderTrack.WorkID WHERE  dbo.WorkOrderTable.IsActive=1 AND dbo.WorkOrderTable.BranchID=" + parms.BranchID;
            query += " AND (CONVERT(DATE, dbo.WorkOrderTrack.CreatedOn) between CONVERT(DATE, '" + Convert.ToDateTime(parms.FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(parms.ToDate).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";


            query += " ORDER BY dbo.WorkOrderTrack.ID Desc";




            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<TodayUpdatesModel>(query);
                return result;
            }
        }
        public async Task<string> GetPreviousStatus(string workCode)
        {

            string query = @"SELECT     dbo.WorkOrderTrack.WorkStatus
              FROM            dbo.WorkOrderTable LEFT OUTER JOIN
              dbo.WorkOrderTrack ON dbo.WorkOrderTable.ID = dbo.WorkOrderTrack.WorkID WHERE  dbo.WorkOrderTable.WorkCode='" + workCode + "' Order by dbo.WorkOrderTrack.ID Desc OFFSET 1 ROWS FETCH NEXT 1 ROWS ONLY;";



            using (var db = GetConnection())
            {
                var result = await db.QueryFirstOrDefaultAsync<string>(query);
                return result;
            }
        }

        public async Task<IEnumerable<ManufactureMaster>> GetPhoneNames(string BranchType)
        {
            string query = "";
            if (BranchType == "")
            {
                query = @"SELECT     Distinct ISNULL(ManufactureName,'') as ManufactureName,BranchType from ManufactureMaster  Where IsActive=1";
            }
            else
            {
                query = @"SELECT     Distinct ISNULL(ManufactureName,'') as ManufactureName,BranchType from ManufactureMaster  Where IsActive=1 AND BranchType='" + BranchType + "'";
            }
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<ManufactureMaster>(query);

                return result;
            }


        }

        public async Task<IEnumerable<WorkOrderModel>> GetWorkOrdersForSuperAdmin(SearchParms parms)
        {
            parms.FixUp();
            string query = @"SELECT        ISNULL(dbo.WorkOrderTable.Manufacture ,'')+ ' ' + ISNULL(dbo.WorkOrderTable.ModelName,'') + ' - ' + ISNULL(dbo.WorkOrderTable.WorkCode,'') AS Manufacture, dbo.WorkOrderTable.WorkCode, dbo.WorkOrderTable.ShopName, 
                         dbo.WorkOrderTable.MaxServiceCost, dbo.WorkOrderTable.DeviceType, dbo.WorkOrderTable.ID, dbo.WorkOrderTable.IMEI, dbo.WorkOrderTable.BranchID, dbo.WorkOrderTable.ModelName,
                             (SELECT        REPLACE(REPLACE(REPLACE(dbo.WorkOrderTable.WorkDescription, '""', ''), '[', ''), ']', '') AS Expr1) AS WorkDescription, dbo.WorkOrderTable.WorkStatus, dbo.WorkOrderTable.ExtraValues, 
                         dbo.WorkOrderTable.CreatedOn, ISNULL(dbo.WorkOrderTable.DeliveredDate,dbo.WorkOrderTable.DeliveryDate) as DeliveryDate,ISNULL(dbo.WorkOrderTable.ContactPerson,'') + ' : ' +ISNULL(dbo.WorkOrderTable.ContactNo,'') AS ContactPerson, dbo.WorkOrderTable.StatusColour, 
                         dbo.WorkOrderTable.UpdatedOn AS LastChangedDate,dbo.WorkOrderTable.DeviceType, dbo.WorkOrderTable.PaymentStatus, dbo.WorkOrderTable.PartialPayment, dbo.WorkOrderTable.AssignedUser,dbo.WorkOrderTable.AssignedUserID
                        ,(select top 1  BranchName from BranchMaster where ID= dbo.workordertable.TransferBranch) as TransferBranch,dbo.workordertable.TransferBranch as TransferBranchID
                        
                            FROM            dbo.WorkOrderTable WHERE  dbo.WorkOrderTable.IsActive=1  AND (dbo.WorkOrderTable.Manufacture like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.WorkCode like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ModelName like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ContactPerson like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ShopName like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.IMEI like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.WorkDescription like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.WorkStatus like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ContactNo like '%" + parms.KeyWord + "%')";

            query += "AND (dbo.WorkOrderTable.BranchID in (select ID from BranchMaster where shopID =(select top 1 ShopID from BranchMaster where id=" + parms.BranchID + ")) " +
                     "OR dbo.WorkOrderTable.ForCompany in (select ID from BranchMaster where shopID =(select top 1 ShopID from BranchMaster where id=" + parms.BranchID + ")))";


            if (parms.StatusType != "All")
            {
                query += " AND LOWER(dbo.WorkOrderTable.WorkStatus)='" + parms.StatusType.ToLower() + "'";
            }
            if (Convert.ToBoolean(parms.IsDateChecked))
            {
                query += " AND (CONVERT(DATE, dbo.WorkOrderTable.CreatedOn) between CONVERT(DATE, '" + Convert.ToDateTime(parms.FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(parms.ToDate).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";
            }

            query += " ORDER BY dbo.WorkOrderTable.CreatedOn Desc";
            query += " OFFSET " + parms.Skip + "ROWS";
            query += " FETCH NEXT " + parms.Take + " ROWS ONLY;";



            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<WorkOrderModel>(query);
                return result;
            }
        }
        public async Task<int> GetWorkOrdersTotalCountForSuperAdmin(SearchParms parms)
        {
            parms.FixUp();
            string query = @"SELECT  Count(ID)  FROM  dbo.WorkOrderTable WHERE dbo.WorkOrderTable.IsActive=1 AND 
             (dbo.WorkOrderTable.Manufacture like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.WorkCode like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ModelName like '%" + parms.KeyWord + "%' OR" +
             " dbo.WorkOrderTable.ContactPerson like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ShopName like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.IMEI like '%" + parms.KeyWord + "%' OR " +
             "dbo.WorkOrderTable.WorkDescription like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.WorkStatus like '%" + parms.KeyWord + "%' OR dbo.WorkOrderTable.ContactNo like '%" + parms.KeyWord + "%')";


            query += "AND (dbo.WorkOrderTable.BranchID in (select ID from BranchMaster where shopID =(select top 1 ShopID from BranchMaster where id=" + parms.BranchID + ")) " +
                "OR dbo.WorkOrderTable.ForCompany in (select ID from BranchMaster where shopID =(select top 1 ShopID from BranchMaster where id=" + parms.BranchID + ")))";


            if (parms.StatusType != "All")
            {
                query += " AND LOWER(dbo.WorkOrderTable.WorkStatus)='" + parms.StatusType.ToLower() + "'";
            }
            if (Convert.ToBoolean(parms.IsDateChecked))
            {
                query += " AND (CONVERT(DATE, CreatedOn) between CONVERT(DATE, '" + Convert.ToDateTime(parms.FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(parms.ToDate).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";
            }



            using (var db = GetConnection())
            {
                var result = await db.QueryFirstOrDefaultAsync<int>(query);
                return result;
            }
        }

        public async Task<int> CheckAPI()
        {
            string query = @"select count(ID) from branchmaster";

            using (var db = GetConnection())
            {
                int result = await db.QueryFirstOrDefaultAsync<int>(query);

                return result;
            }


        }

        public async Task<IEnumerable<ChangesOnlyModel>> GetChangesOfWorkOrder(WorkOrderEditParms workorderModel)
        {
            UserWiseVersionModel userStatus = await GetUserStatus(workorderModel.UserID);
            if (userStatus.UserActvieStatus)
            {
                string query = "";
                if (workorderModel != null)
                {
                    query = @"SELECT ParentID,ChangeOnly from WorkOrderUpdateHistory Where IsActive=1 and ChangeOnly is not null and ParentID=" + workorderModel.WorkID;
                }

                using (var db = GetConnection())
                {
                    var result = await db.QueryAsync<ChangesOnlyModel>(query);

                    return result;
                }

            }
            else
            {
                throw new ArgumentNullException("Anonymous User", "User has no access");
            }
        }

        public async Task<IEnumerable<StatusModel>> GetStatusList(int branchId, string userType)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@branchID", Convert.ToInt32(branchId));

            string query = @"select ID,Status,CanMove,SortOrder,CustomerShow from WorkStatusData Where BranchID=@branchID and IsActive=1";

            if (userType != "" && userType != null)
            {
                query += " AND AllowedUserType like '%" + userType + "%'";
            }
            query += " Order by SortOrder asc";
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<StatusModel>(query, param);
                return result;
            }
        }

        public async Task<string> GetStatusListForiNtegration(int branchId)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@branchID", Convert.ToInt32(branchId));

            string query = @"SELECT W1.ID,W1.Status,(SELECT STUFF((SELECT ',' + W2.Status FROM WorkStatusData W2 WHERE ',' + REPLACE(W1.CanMove, ' ', '') + ',' 
                  LIKE '%,' + CAST(W2.ID AS VARCHAR(10)) + ',%' FOR XML PATH(''), TYPE ).value('.', 'NVARCHAR(MAX)'), 1, 1, '')) AS CanMove,W1.SortOrder,
                  W1.CustomerShow FROM WorkStatusData W1 WHERE W1.BranchID = @branchID AND W1.IsActive = 1;";


            using (var db = GetConnection())
            {
                IEnumerable<StatusModel> result = await db.QueryAsync<StatusModel>(query, param);
                return Newtonsoft.Json.JsonConvert.SerializeObject(result);
            }
        }


        public async Task<IEnumerable<BranchDTO>> GetBranchesUnderCompany(BranchParms parm)
        {
            string query = @"select ID,BranchName,Place from branchmaster where IsActive=1 and ID!=" + parm.BranchID + " and id in(select id from branchmaster where shopID=(select Top 1 shopID from branchmaster where id=" + parm.BranchID + "))";

            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<BranchDTO>(query);

                return result;
            }


        }

        public async Task<string> UpdateWorkOrderByBranchType(WorkEditDTO workOrderModel)
        {
            try
            {
                if (workOrderModel == null) return "Failed";
                string query = @"SELECT * from [WorkOrderTable] where ID=" + workOrderModel.ID;
                using (var Connection = GetConnection())
                {
                    var CurrentFieldData = await Connection.QueryFirstOrDefaultAsync<object>(query);

                    if (CurrentFieldData == null)
                        throw new DomainException(workOrderModel.ID + " is not found.");
                    float MaxServiceCost = 0;
                    float.TryParse(workOrderModel.MaxServiceCost, out MaxServiceCost);
                    float MinServiceCost = 0;
                    float.TryParse(workOrderModel.MinServiceCost, out MinServiceCost);
                    float ServiceCost = 0;
                    float.TryParse(workOrderModel.ServiceCost, out ServiceCost);
                    float AdvanceServiceCost = 0;
                    float.TryParse(workOrderModel.AdvanceServiceCost, out AdvanceServiceCost);
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@ID", Convert.ToInt32(workOrderModel.ID), DbType.Int32, ParameterDirection.Input, -1);
                    param.Add("@Manufacture", workOrderModel.Manufacture, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@ModelName", workOrderModel.ModelName, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@WorkDescription", workOrderModel.WorkDescription, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@UpdatedOn", DateTime.Now, DbType.DateTime, ParameterDirection.Input, -1);
                    param.Add("@DeliveryDate", Convert.ToDateTime(workOrderModel.DeliveryDate), DbType.DateTime, ParameterDirection.Input, -1);
                    param.Add("@UpdatedBy", Convert.ToInt32(workOrderModel.UpdatedBy), DbType.Int32, ParameterDirection.Input, -1);
                    param.Add("@BranchID", Convert.ToInt32(workOrderModel.BranchID), DbType.Int32, ParameterDirection.Input, -1);
                    param.Add("@IMEI", workOrderModel.IMEI, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@ContactPerson", workOrderModel.ContactPerson, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@ContactNo", workOrderModel.ContactNo, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@EmailID", workOrderModel.EmailID, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@ContactAddress", workOrderModel.ContactAddress, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@Pattern", workOrderModel.Pattern == null ? "" : workOrderModel.Pattern, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@ShopName", workOrderModel.ShopName == null ? "" : workOrderModel.ShopName, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@Accessories", workOrderModel.Accessories == null ? "" : workOrderModel.Accessories, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@CurrentFieldData", JsonConvert.SerializeObject(CurrentFieldData), DbType.String, ParameterDirection.Input, -1);
                    param.Add("@MinServiceCost", MinServiceCost, DbType.Double, ParameterDirection.Input, -1);
                    param.Add("@MaxServiceCost", MaxServiceCost, DbType.Double, ParameterDirection.Input, -1);
                    param.Add("@AdvanceSeviceCost", AdvanceServiceCost, DbType.Double, ParameterDirection.Input, -1);
                    param.Add("@ServiceCost", ServiceCost, DbType.Double, ParameterDirection.Input, -1);

                    param.Add("@AssignedUserID", (workOrderModel.AssignedUserID), DbType.Int32, ParameterDirection.Input, -1);
                    param.Add("@AssignedUser", (workOrderModel.AssignedUser), DbType.String, ParameterDirection.Input, -1);
                    param.Add("@DeviceType", workOrderModel.DeviceType, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@BranchType", workOrderModel.BranchType, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@DeviceImage", workOrderModel.DeviceImage, DbType.String, ParameterDirection.Input, -1);
                    param.Add("@ApprovedAmount", workOrderModel.ApprovedAmount, DbType.Double, ParameterDirection.Input, -1);
                    param.Add("@Cost", workOrderModel.Cost, DbType.Double, ParameterDirection.Input, -1);
                    param.Add("@Payment", workOrderModel.Payment, DbType.Double, ParameterDirection.Input, -1);
                    param.Add("@Discount", workOrderModel.Discount, DbType.Double, ParameterDirection.Input, -1);
                    param.Add("@Balance", workOrderModel.Balance, DbType.Double, ParameterDirection.Input, -1);
                    param.Add("@ChangeOnly", workOrderModel.ChangeOnly, DbType.String, ParameterDirection.Input, -1);
                    var result = Connection.ExecuteAsync("UpdateWorkOrderByBranchType", param, null, null, CommandType.StoredProcedure).Result;
                    if (result > 0)
                        return GeneralDTO.SuccessMessage;
                    else
                        return GeneralDTO.FailedMessage;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public async Task<IEnumerable<InsertShop>> GetAllUserShops(int userId)
        {

            if (userId < 1)
                throw new ArgumentNullException(nameof(userId));


            string query = @"Select ShopMaster.ID, ShopName,BranchMaster.Id as BranchID,BranchMaster.BranchName,BranchCode,BranchMaster.Place, StaffMaster.Name,StaffMaster.Username, StaffMaster.CreatedBy, StaffMaster.PhoneNumber from ShopMaster
join BranchMaster on BranchMaster.ShopID = ShopMaster.ID
join StaffMaster on StaffMaster.BranchID = BranchMaster.ID
 where BranchMaster.Createdby in (select ID from staffmaster where IsAdmin=1 and BranchID in (select BranchID from staffmaster where ID=@UserID))";
            //(Select ShopID from BranchMaster where Id = @BranchId)

            using (var connection = GetConnection())
            {
                var shopinfos = await connection.QueryAsync<InsertShop>(query, new { UserID = userId });
                return shopinfos;
            }

        }
        public async Task<IEnumerable<BranchUserModel>> GetBranchUsers(BranchModel branch)
        {
            if (string.IsNullOrEmpty(branch.BranchID))
                throw new ArgumentNullException("Branch Id is required");

            string Query = @"SELECT        dbo.StaffMaster.Name,dbo.StaffMaster.Designation, dbo.UserTypeMaster.UserType, dbo.StaffMaster.IsAdmin, dbo.StaffMaster.PrivilegeJson,dbo.StaffMaster.StatusPrivilegeJson, dbo.StaffMaster.PhoneNumber, dbo.StaffMaster.Username, dbo.StaffMaster.ID  as UserID, 
                         dbo.BranchMaster.BranchName, dbo.StaffMaster.BranchID
FROM            dbo.BranchMaster LEFT OUTER JOIN
                         dbo.StaffMaster ON dbo.BranchMaster.ID = dbo.StaffMaster.BranchID LEFT OUTER JOIN
                         dbo.UserTypeMaster ON dbo.StaffMaster.UserType = dbo.UserTypeMaster.ID
WHERE    dbo.StaffMaster.IsActive=1 AND dbo.StaffMaster.BranchID in((select ID from branchMaster where ShopID=(select ShopID from branchmaster where id=" + branch.BranchID + ")))";

            using (var Connection = GetConnection())
            {
                var branchUsers = await Connection.QueryAsync<BranchUserModel>(Query);

                foreach (var item in branchUsers)
                {
                    item.Features = JsonSeralization.DeSeralize<Dictionary<UserFunctionality, bool>>(item.PrivilegeJson);
                    item.JobStatusPrivileges = JsonSeralization.DeSeralize<Dictionary<StatusFunctionality, bool>>(item.StatusPrivilegeJson);
                }

                return branchUsers;
            }
        }
        public async Task<MessageParams> GetPasscodeByWorkId(long WorkId)
        {
            string query = @"select WorkStatus,WorkCode,(select ContactNo from BranchMaster where BranchMaster.id=WorkOrderTable.BranchID) as ContactNo,(select BranchName from BranchMaster where BranchMaster.id=WorkOrderTable.BranchID) as BranchName,
(select PassCode from LedgerLogin where LedgerLogin.BillID=WorkOrderTable.ID) as PassCode from WorkOrderTable where WorkOrderTable.ID=" + WorkId;


            using (var db = GetConnection())
            {
                return await db.QueryFirstAsync<MessageParams>(query);
            }
        }

        public async Task<IEnumerable<DeviceTypeMaster>> GetDeviceTypes(string BranchType)
        {
            string query = "";
            if (BranchType == "")
            {
                query = @"SELECT     Distinct ISNULL(DeviceType,'') as DeviceType from DeviceTypeMaster  Where IsActive=1";
            }
            else
            {
                query = @"SELECT     Distinct ISNULL(DeviceType,'') as DeviceType from DeviceTypeMaster  Where IsActive=1 AND BranchType='" + BranchType + "'";
            }
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<DeviceTypeMaster>(query);

                return result;
            }


        }
        public async Task<IEnumerable<StatusModel>> GetShopVisibleStatusesAPI(BranchParms parms)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@branchID", Convert.ToInt32(parms.BranchID));
            string query = @"select ID,Status,CanMove,SortOrder from WorkStatusData Where BranchID=@branchID Order by SortOrder asc";
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<StatusModel>(query, param);
                return result;
            }
        }

        public async Task<IEnumerable<UsageInvoiceModel>> GetUsageInvoices(string FromDate, string ToDate)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@ThisMonthFirstDate", FromDate, DbType.DateTime, ParameterDirection.Input, -1);
            param.Add("@ThisMonthLastDate", Convert.ToDateTime(ToDate).AddDays(1), DbType.DateTime, ParameterDirection.Input, -1);

            using (var Connection = GetConnection())
            {
                var result = await Connection.QueryAsync<UsageInvoiceModel>("GenerateAnalyticsForInvoiceBill", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<IEnumerable<BranchPdfModel>> GetBillableBranchesByBillDate(string FromDate, string ToDate)
        {
            string query = @"select ID as BranchId,BranchName from BranchMaster where IsActive=1  and IsShop<>1 and BranchName not like '%q5%' and ID in(Select Distinct branchId from WorkOrderTable where CreatedOn between '" + Convert.ToDateTime(FromDate).Date + "' and '" + Convert.ToDateTime(ToDate).AddDays(1).Date + "')";

            using (var Connection = GetConnection())
            {
                var result = await Connection.QueryAsync<BranchPdfModel>(query);

                return result;
            }
        }
        public async Task<string> GenerateBillBasedOnSubscriptionForInvoice(string FromDate, string ToDate, int BranchId)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@ThisMonthFirstDate", FromDate, DbType.DateTime, ParameterDirection.Input, -1);
            param.Add("@ThisMonthLastDate", Convert.ToDateTime(ToDate).AddDays(1), DbType.DateTime, ParameterDirection.Input, -1);
            param.Add("@BranchId", BranchId, DbType.Int32, ParameterDirection.Input, -1);

            using (var Connection = GetConnection())
            {
                var result = await Connection.ExecuteScalarAsync<string>("GenerateBillBasedOnSubscriptionForInvoice", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<ExpressJobReturnModel> SaveExpressWorkOrder(ExpressJobDTO workOrderModel, string PassCode)
        {
            try
            {
                if (workOrderModel == null)
                    throw new ArgumentNullException("Input is null or empty");

                DynamicParameters param = new DynamicParameters();
                param.Add("@Manufacture", workOrderModel.Manufacture, DbType.String, ParameterDirection.Input, -1);
                param.Add("@WorkCaption", workOrderModel.WorkCaption, DbType.String, ParameterDirection.Input, -1);

                param.Add("@CreatedOn", DateTime.Now, DbType.DateTime, ParameterDirection.Input, -1);
                param.Add("@CreatedBy", Convert.ToInt32(workOrderModel.CreatedBy), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@BranchID", Convert.ToInt32(workOrderModel.BranchID), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@IMEI", workOrderModel.IMEI, DbType.String, ParameterDirection.Input, -1);
                param.Add("@ContactPerson", workOrderModel.ContactPerson, DbType.String, ParameterDirection.Input, -1);
                param.Add("@contactNo", workOrderModel.ContactNo, DbType.String, ParameterDirection.Input, -1);
                param.Add("@PassCode", PassCode, DbType.String, ParameterDirection.Input, -1);
                param.Add("@MaxServiceCost", workOrderModel.MaxServiceCost != null ? Convert.ToDouble(workOrderModel.MaxServiceCost) : 0, DbType.Double, ParameterDirection.Input, -1);

                using (var db = GetConnection())
                {
                    var result = await db.QueryFirstOrDefaultAsync<ExpressJobReturnModel>("SaveExpressWorkOrder", param, null, null, CommandType.StoredProcedure);

                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                //   return ex.Message;
                throw;
            }
        }

        public async Task<ExpressJobReturnModel> SaveExpressWorkOrderByBranchType(ExpressJobDTO workOrderModel, string PassCode)
        {
            try
            {
                if (workOrderModel == null)
                    throw new ArgumentNullException("Input is null or empty");

                DynamicParameters param = new DynamicParameters();
                param.Add("@Manufacture", workOrderModel.Manufacture, DbType.String, ParameterDirection.Input, -1);
                param.Add("@WorkCaption", workOrderModel.WorkCaption, DbType.String, ParameterDirection.Input, -1);

                param.Add("@CreatedOn", DateTime.Now, DbType.DateTime, ParameterDirection.Input, -1);
                param.Add("@CreatedBy", Convert.ToInt32(workOrderModel.CreatedBy), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@BranchID", Convert.ToInt32(workOrderModel.BranchID), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@IMEI", workOrderModel.IMEI, DbType.String, ParameterDirection.Input, -1);
                param.Add("@ContactPerson", workOrderModel.ContactPerson, DbType.String, ParameterDirection.Input, -1);
                param.Add("@contactNo", workOrderModel.ContactNo, DbType.String, ParameterDirection.Input, -1);
                param.Add("@PassCode", PassCode, DbType.String, ParameterDirection.Input, -1);
                param.Add("@MaxServiceCost", workOrderModel.MaxServiceCost != null ? Convert.ToDouble(workOrderModel.MaxServiceCost) : 0, DbType.Double, ParameterDirection.Input, -1);
                param.Add("@DeviceType", workOrderModel.DeviceType, DbType.String, ParameterDirection.Input, -1);
                param.Add("@BranchType", workOrderModel.BranchType, DbType.String, ParameterDirection.Input, -1);
                using (var db = GetConnection())
                {
                    var result = await db.QueryFirstOrDefaultAsync<ExpressJobReturnModel>("SaveExpressWorkOrderByBranchType", param, null, null, CommandType.StoredProcedure);

                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                //   return ex.Message;
                throw;
            }
        }

        public async Task<int> GetBranchIdOfUser(UserIDParam parms)
        {
            string query = @"select BranchID from StaffMaster where ID=" + parms.UserID;


            using (var db = GetConnection())
            {
                return await db.QueryFirstAsync<int>(query);
            }
        }
        public async Task<int> GetAuthResult(AnalyserParams Params)
        {
            string query = @"select count(ID) from Login_Log where UserId=" + Params.UserID + " and AuthKey='" + Params.AuthKey + "'";

            using (var db = GetConnection())
            {
                var result = await db.QueryFirstOrDefaultAsync<int>(query);


                return result;

            }
        }

        public async Task<WorkOrderHistory> GetWorkOrderHistory(int workOrderId)
        {
            string sql = @"SELECT * FROM WorkOrderTable WHERE Id = @WorkOrderId; 
                           SELECT ChangedData FROM WorkOrderUpdateHistory WHERE ParentId = @WorkOrderId and IsActive = 1;";

            using (var db = GetConnection())
            {
                using (var multi = db.QueryMultiple(sql, new { WorkOrderId = workOrderId }))
                {
                    var workOrder = multi.ReadFirstOrDefault<WorkOrderModel>();

                    if (workOrder == null)
                        throw new DomainException(workOrderId + " is not found");
                    var workOrderHistory = await multi.ReadAsync<string>();


                    var workOrderHistoryResult = new WorkOrderHistory();
                    workOrder.WorkDescription = workOrder.WorkDescription.ToRemoveWorkDescriptions();
                    workOrderHistoryResult.WorkOrder = workOrder;

                    var history = new List<WorkOrderModel>();
                    foreach (var item in workOrderHistory)
                    {

                        var datas = JsonSeralization.DeSeralize<IEnumerable<WorkOrderModel>>(item);
                        history.AddRange(datas);

                        //TODO Make the data to Json Object and remove the check
                        #region Data is inconsistent in json column


                        #endregion


                    }
                    workOrderHistoryResult.History = history;

                    return workOrderHistoryResult;
                }
            }

        }

        public async Task<IEnumerable<PollutionSMSModel>> GetWorkOrdersForPollutionSMS(PollutionParam parms)
        {

            string query = @"SELECT        ISNULL(dbo.WorkOrderTable.Manufacture,'') AS VehicleNumber,dbo.workordertable.ID as PollutionID, 
                         ISNULL(dbo.WorkOrderTable.ContactNo,'') AS PhoneNumber,convert(varchar(10),deliverydate,103) as DueDate
                    
                    FROM            dbo.WorkOrderTable WHERE  dbo.WorkOrderTable.IsActive=1 and SentReminder=0";

            query += " AND (dbo.WorkOrderTable.BranchID=" + parms.BranchID + ")";

            if (parms.ReminderDate == "" || parms.ReminderDate.ToLower() == "string")
            {
                query += " AND  convert(varchar(10),ReminderDate,103)=convert(varchar(10),getdate(),103)";
            }
            else
            {
                query += " AND  convert(varchar(10),ReminderDate,105)=convert(varchar(10),'" + Convert.ToDateTime(parms.ReminderDate).ToString("dd-MM-yyyy") + "',105)";
            }

            query += " ORDER BY dbo.WorkOrderTable.CreatedOn Desc";




            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<PollutionSMSModel>(query);
                return result;
            }
        }

        public async Task<int> UpdateReminderStatus(int PollutionID)
        {
            string query = "";

            query = "Update WorkOrderTable set SentReminder=1,UpdatedOn='" + DateTime.Now.ToString("yyyy-MM-dd") + "' Where  dbo.WorkOrderTable.IsActive=1 AND (dbo.WorkOrderTable.ID=" + PollutionID + ")";

            using (var db = GetConnection())
            {
                return await db.ExecuteAsync(query);
            }


        }

        public async Task<string> DeleteAllWorksByBranch(DeleteOrderModel parm)
        {

            try
            {
                if (parm == null) return null;
                DynamicParameters param = new DynamicParameters();
                param.Add("@BranchID", Convert.ToInt32(parm.BranchID), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@UpdatedBy", Convert.ToInt32(parm.UpdatedBy), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@UpdatedOn", Convert.ToDateTime(parm.UpdatedOn), DbType.DateTime, ParameterDirection.Input, -1);
                using (var Connection = GetConnection())
                {
                    var result = await Connection.ExecuteScalarAsync<string>("DeleteAllWorksByBranch", param, null, null, CommandType.StoredProcedure);
                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        public async Task<IEnumerable<ServicePaymentModel>> GetPaymentData(SearchParms parms)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@branchID", Convert.ToInt32(parms.BranchID));
            string query = @"SELECT        dbo.WorkOrderTable.Manufacture,dbo.WorkOrderTable.AdvanceServiceCost,dbo.WorkOrderTable.WorkCode,dbo.WorkOrderTable.IMEI, dbo.WorkOrderTable.ModelName,
 dbo.WorkOrderTable.ContactPerson,dbo.WorkOrderTable.ShopName,  dbo.ServicePayments.UpdatedOn as DeliveryDate,
  dbo.ServicePayments.Comments,(SELECT CASE  WHEN dbo.ServicePayments.Comments!='Advance' or dbo.ServicePayments.Comments is null 
                                THEN dbo.ServicePayments.ServiceCost ELSE 0 END )as ServiceCost
FROM            dbo.WorkOrderTable RIGHT OUTER JOIN
                         dbo.ServicePayments ON dbo.WorkOrderTable.ID = dbo.ServicePayments.WorkOrderID
WHERE        (dbo.WorkOrderTable.BranchID = @branchID OR dbo.WorkOrderTable.ForCompany =@branchID) And  (dbo.ServicePayments.ServiceCost>0 or  dbo.WorkOrderTable.AdvanceServiceCost>0)  And dbo.ServicePayments.IsActive = 1  AND (CONVERT(DATE, dbo.ServicePayments.CreatedOn) between CONVERT(DATE, '" + Convert.ToDateTime(parms.FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(parms.ToDate).ToString("dd-MMM-yyyy hh:mm:ss") + "')) order by dbo.WorkOrderTable.UpdatedOn Desc";
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<ServicePaymentModel>(query, param);
                return result;
            }

        }

        public async Task<IEnumerable<WorkOrderModelPDF>> GetWorkOrdersForPdfExport(PDFExportModel parms, DateTime FromDate, DateTime ToDate)
        {

            string query = @"SELECT dbo.WorkOrderTable.Manufacture , dbo.WorkOrderTable.WorkCode, dbo.WorkOrderTable.ShopName, 
                         dbo.WorkOrderTable.MaxServiceCost, dbo.WorkOrderTable.IMEI, dbo.WorkOrderTable.ModelName,
                             (SELECT        REPLACE(REPLACE(REPLACE(dbo.WorkOrderTable.WorkDescription, '""', ''), '[', ''), ']', '') AS Expr1) AS WorkDescription, dbo.WorkOrderTable.WorkStatus, dbo.WorkOrderTable.ExtraValues, 
                       Convert(varchar(12),dbo.WorkOrderTable.CreatedOn,106) AS WOrkCreated, Convert(varchar(12),ISNULL(dbo.WorkOrderTable.DeliveredDate,dbo.WorkOrderTable.DeliveryDate) as DeliveryDate,106) as DeliveryDate, dbo.WorkOrderTable.ContactPerson,dbo.WorkOrderTable.ContactNo, dbo.WorkOrderTable.PaymentStatus, dbo.WorkOrderTable.PartialPayment, dbo.WorkOrderTable.AssignedUser
                            FROM            dbo.WorkOrderTable WHERE  dbo.WorkOrderTable.IsActive=1";

            query += "AND (dbo.WorkOrderTable.BranchID=" + parms.BranchID + " OR dbo.WorkOrderTable.ForCompany=" + parms.BranchID + " OR dbo.WorkOrderTable.TransferBranch=" + parms.BranchID + ")";
            if (parms.ReportType == "Today")
            {
                query += " AND (CONVERT(DATE, dbo.WorkOrderTable.CreatedOn,106) = CONVERT(DATE, '" + Convert.ToDateTime(FromDate).ToString("dd-MMM-yyyy") + "',106))";
            }
            else
            {
                query += " AND (CONVERT(DATE, dbo.WorkOrderTable.CreatedOn) between CONVERT(DATE, '" + Convert.ToDateTime(FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(ToDate).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";
            }
            if (parms.StatusType != "")
            {
                query += " AND (dbo.WorkOrderTable.WorkStatus='" + parms.StatusType + "')";
            }
            query += " ORDER BY dbo.WorkOrderTable.CreatedOn Desc";




            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<WorkOrderModelPDF>(query);
                return result;
            }
        }

        public async Task<UserModel> GetUserDetails(int BranchID)
        {
            string query = @"select top 1 Username,Password,(select BranchName from BranchMaster where ID=branchid) as BranchName from staffmaster where IsAdmin=1 and IsActive=1 and branchid=" + BranchID;

            using (var db = GetConnection())
            {
                UserModel result = await db.QueryFirstOrDefaultAsync<UserModel>(query);

                return result;
            }


        }

        public async Task<IEnumerable<CustomerMobileDetails>> GetBranchWiseCustomerDetails(BranchParms BranchParms)
        {
            using (var db = GetConnection())
            {
                string query = @"select ContactNo as MobileNumber,ContactPerson as CustomerName from [dbo].[WorkOrderTable] Where BranchID=" + BranchParms.BranchID;
                IEnumerable<CustomerMobileDetails> customerDetails = await db.QueryAsync<CustomerMobileDetails>(query);

                return customerDetails;
            }
        }
        public async Task<IEnumerable<AnalysticsModel>> AnalyticsForInvoice(AnalysticsParam parm)
        {

            try
            {
                if (parm == null) return null;
                DynamicParameters param = new DynamicParameters();
                param.Add("@ThisMonthFirstDate", (Convert.ToDateTime(parm.FromDate).ToString("yyyy-MM-dd")), DbType.String, ParameterDirection.Input, -1);
                param.Add("@ThisMonthLastDate", (Convert.ToDateTime(parm.ToDate).AddDays(1).ToString("yyyy-MM-dd")), DbType.String, ParameterDirection.Input, -1);

                using (var Connection = GetConnection())
                {
                    var result = await Connection.QueryAsync<AnalysticsModel>("AnalyticsForInvoice", param, null, null, CommandType.StoredProcedure);
                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        public async Task<IEnumerable<ShopOutstandingAmountModel>> GetShopOutstandingAmount(int BranchId)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchID", BranchId, DbType.Int16, ParameterDirection.Input, -1);


            using (var Connection = GetConnection())
            {
                var result = await Connection.QueryAsync<ShopOutstandingAmountModel>("GetShopOutStandingAmountForCheck", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<int> CorrectDataOfShopForAccounts(CorrectShopLedgerAccountsModel parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@ShopLedgerID", parm.ShopLedgerID, DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@Amount", parm.ShopLedgerID, DbType.Double, ParameterDirection.Input, -1);
            param.Add("@ParentBranchID", parm.ParentBranchID, DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@ShopID", parm.ShopID, DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@CreatedBy", parm.CreatedBy, DbType.Int32, ParameterDirection.Input, -1);


            using (var Connection = GetConnection())
            {
                var result = await Connection.ExecuteScalarAsync<int>("CorrectDataOfShopForAccounts", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<string> CopyBranchStatus(int FromBranch, int ToBranch)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@FromBranchID", FromBranch, DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@ToBranchID", ToBranch, DbType.Int32, ParameterDirection.Input, -1);



            using (var Connection = GetConnection())
            {
                var result = await Connection.ExecuteScalarAsync<string>("CopyBranchStatus", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<string> GetShopOutStandingAmountForUpdatingDifferenceAmount(int BranchID)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchID", BranchID, DbType.Int32, ParameterDirection.Input, -1);
            using (var Connection = GetConnection())
            {
                var result = await Connection.ExecuteScalarAsync<string>("GetShopOutStandingAmountForUpdatingDifferenceAmount", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<IEnumerable<ShopOutstandingCheckModel>> GetShopOutStandingAmountForCheck(int BranchID)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchID", BranchID, DbType.Int32, ParameterDirection.Input, -1);
            using (var Connection = GetConnection())
            {
                var result = await Connection.QueryAsync<ShopOutstandingCheckModel>("GetShopOutStandingAmountForCheck", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<BranchDTO> GetBranchIDByUsername(string userName)
        {

            string query = @"select Id,BranchName,Place from BranchMaster where id in (select BranchID from StaffMaster where Username='" + userName + "')";



            using (var db = GetConnection())
            {
                var result = await db.QueryFirstOrDefaultAsync<BranchDTO>(query);
                return result;
            }
        }
        public async Task<IEnumerable<UsageInvoiceModel>> GetUsageInvoicesByBranch(int BranchId)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchId", BranchId, DbType.Int32, ParameterDirection.Input, -1);



            using (var Connection = GetConnection())
            {
                var result = await Connection.QueryAsync<UsageInvoiceModel>("GetUsageInvoicesByBranch", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<IEnumerable<InvoicePaymentModel>> GetInvoicePayments(int BranchId)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchId", BranchId, DbType.Int32, ParameterDirection.Input, -1);



            using (var Connection = GetConnection())
            {
                var result = await Connection.QueryAsync<InvoicePaymentModel>("GetInvoicePayments", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<string> UpdatePaymentStatus(InvoicePaymentParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchId", parm.BranchId, DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@Amount", parm.Amount, DbType.Double, ParameterDirection.Input, -1);
            param.Add("@InvoiceDate", parm.InvoiceDate, DbType.String, ParameterDirection.Input, -1);

            using (var Connection = GetConnection())
            {
                var result = await Connection.ExecuteScalarAsync<string>("UpdatePaymentStatus", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<string> UpdateMonthlyCreditLimit(int branchId, int MonthlyCreditLimit)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchId", branchId, DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@MonthlyCreditLimit", MonthlyCreditLimit, DbType.Double, ParameterDirection.Input, -1);

            using (var Connection = GetConnection())
            {
                var result = await Connection.ExecuteScalarAsync<string>("UpdateMonthlyCreditLimit", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<string> DeleteInvoicePayment(StaffDeleteModel parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@InvoiceId", parm.ID, DbType.Int32, ParameterDirection.Input, -1);


            using (var Connection = GetConnection())
            {
                var result = await Connection.ExecuteScalarAsync<string>("DeleteInvoicePayment", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<PaymentDetailsModel> GetPaymentDetailsByBranch(BranchModel parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchId", parm.BranchID, DbType.Int32, ParameterDirection.Input, -1);


            using (var Connection = GetConnection())
            {
                var result = await Connection.QueryFirstAsync<PaymentDetailsModel>("GetPaymentDetailsByBranch", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<IEnumerable<PaymentDetailsModel>> GetPaymentDetailsForAllBranch()
        {



            using (var Connection = GetConnection())
            {
                var result = await Connection.QueryAsync<PaymentDetailsModel>("GetPaymentDetailsByBranch", null, null, null, CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<string> SaveSMSLog(int BranchId, string Mobile, string Message, bool Sent, string JobNumber, string MessageType)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchId", BranchId, DbType.Int64, ParameterDirection.Input, -1);
            param.Add("@Mobile", Mobile, DbType.String, ParameterDirection.Input, -1);
            param.Add("@Message", Message, DbType.String, ParameterDirection.Input, -1);
            param.Add("@Sent", Sent, DbType.Boolean, ParameterDirection.Input, -1);
            param.Add("@JobNumber", JobNumber, DbType.String, ParameterDirection.Input, -1);
            param.Add("@MessageType", MessageType, DbType.String, ParameterDirection.Input, -1);
            using (var db = GetConnection())
            {
                var result = await db.ExecuteScalarAsync<string>("SaveSMSLog", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<string> ChangePaymentBanner(PaymentBannerModel parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchId", parm.BranchID, DbType.Int32, ParameterDirection.Input, -1);


            using (var Connection = GetConnection())
            {
                var result = await Connection.ExecuteScalarAsync<string>("ChangePaymentBanner", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<string> UpdateDifferentStatusesByType(UpdatingStatusTypeParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchId", parm.BranchID, DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@StatusType", parm.StatusType, DbType.String, ParameterDirection.Input, -1);


            using (var Connection = GetConnection())
            {
                var result = await Connection.ExecuteScalarAsync<string>("UpdateDifferentStatusesByType", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<UserWiseVersionModel> GetBranchStatus(int BranchId)
        {
            using (var db = GetConnection())
            {
                DynamicParameters param = new DynamicParameters();
                param.Add("@BranchId", BranchId);
                var result = await db.QueryFirstOrDefaultAsync<UserWiseVersionModel>("GetBranchStatus", param, null, null, CommandType.StoredProcedure);
                return result;
            }

        }

        public async Task<string> InsertOrUpdateServicelistDataFromSalesPOS(ServicelistDataParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchId", parm.BranchId, DbType.String, ParameterDirection.Input, -1);
            param.Add("@WorkId", parm.WorkId, DbType.Int64, ParameterDirection.Input, -1);
            param.Add("@CreatedBy", parm.CreatedBy, DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@ServiceCost", parm.ServiceCost, DbType.Decimal, ParameterDirection.Input, -1);
            param.Add("@PartsQty", parm.PartsQty, DbType.Decimal, ParameterDirection.Input, -1);
            param.Add("@PartsCost", parm.PartsCost, DbType.Decimal, ParameterDirection.Input, -1);
            param.Add("@TotalAmount", parm.TotalAmount, DbType.Decimal, ParameterDirection.Input, -1);
            param.Add("@Cash", parm.Cash, DbType.Decimal, ParameterDirection.Input, -1);
            param.Add("@UPI", parm.UPI, DbType.Decimal, ParameterDirection.Input, -1);
            param.Add("@Credit", parm.Credit, DbType.Decimal, ParameterDirection.Input, -1);
            param.Add("@ThirdPartyOrderId", parm.ThirdPartyOrderId, DbType.String, ParameterDirection.Input, -1);




            using (var Connection = GetConnection())
            {
                var result = await Connection.ExecuteScalarAsync<string>("InsertOrUpdateServicelistDataFromSalesPOS", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<int> GetBranchIdUsingSellerUUID(string UUId)
        {
            string query = @"SELECT isnull(ID,0) FROM BranchMaster WHERE JSON_VALUE(SalesPOSSettings, '$.SellerUnique') = '" + UUId + "'";


            using (var db = GetConnection())
            {
                return await db.QueryFirstOrDefaultAsync<int>(query);
            }
        }

        public async Task<string> UpdateSalesPosOrderId(int WorkOrderId, string SalesPosOrderId)
        {
            string query = @"update WorkOrderTable set SalesPosOrderId='" + SalesPosOrderId + "',UpdatedOn='" + DateTime.Now + "' where WorkOrderTable.Id=" + WorkOrderId + ";";

            using (var db = GetConnection())
            {
                int result = await db.ExecuteAsync(query);
                if (result > 0)
                    return "Success";
                else
                    return "Failed";

            }
        }

        public async Task<string> UpdatePaymentStatusByIdForPos(int workOrderId, string paymentStatus, int updatedBy)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@WorkOrderId", workOrderId, DbType.String, ParameterDirection.Input, -1);
            param.Add("@PaymentStatus", paymentStatus, DbType.String, ParameterDirection.Input, -1);
            //param.Add("@PartialAmount", 0, DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@UpdatedBy", updatedBy, DbType.Decimal, ParameterDirection.Input, -1);





            using (var Connection = GetConnection())
            {
                var result = await Connection.ExecuteScalarAsync<string>("UpdatePaymentStatusByIdForPos", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }



        #endregion
        #region Usermanagement
        public async Task<string> InsertUserWiseJobCost(UserJobCostParams parm)
        {

            try
            {
                if (parm == null) return null;
                DynamicParameters param = new DynamicParameters();
                param.Add("@UserWiseJobs", (parm.jobsList), DbType.Object, ParameterDirection.Input, -1);
                param.Add("@UserWiseJobsJson", (parm.JobsListJson), DbType.String, ParameterDirection.Input, -1);
                param.Add("@WorkDescription", (parm.WorkDescription), DbType.String, ParameterDirection.Input, -1);
                param.Add("@CustomerDescription", (parm.CustomerDescription), DbType.String, ParameterDirection.Input, -1);
                param.Add("@UpdatedOn", (parm.UpdatedOn), DbType.String, ParameterDirection.Input, -1);
                param.Add("@UpdatedBy", (parm.UpdatedBy), DbType.String, ParameterDirection.Input, -1);
                param.Add("@ServiceCost", (parm.ServiceCost), DbType.String, ParameterDirection.Input, -1);


                using (var Connection = GetConnection())
                {
                    var result = await Connection.ExecuteScalarAsync<string>("InsertUserWiseJobCost", param, null, null, CommandType.StoredProcedure);
                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public async Task<string> UpdateUserWiseJobCost(UserJobCostParams parm)
        {

            try
            {
                if (parm == null) return null;
                DynamicParameters param = new DynamicParameters();
                param.Add("@UpdateJobCost", (parm.jobsList), DbType.Object, ParameterDirection.Input, -1);
                param.Add("@UserWiseJobsJson", (parm.JobsListJson), DbType.String, ParameterDirection.Input, -1);

                using (var Connection = GetConnection())
                {
                    var result = await Connection.ExecuteScalarAsync<string>("UpdateUserWiseJobCost", param, null, null, CommandType.StoredProcedure);
                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public async Task<IEnumerable<UserWiseJobModel>> GetUserWiseJobList(UserIDParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@UserID", parm.UserID);
            string query = @"SELECT dbo.UserJobCost.JobCost, dbo.UserJobCost.Status, dbo.StaffMaster.Name, dbo.StaffMaster.Username, dbo.WorkOrderTable.Manufacture, dbo.WorkOrderTable.ModelName, dbo.WorkOrderTable.WorkCaption, 
                         dbo.WorkOrderTable.WorkStatus, dbo.WorkOrderTable.WorkDescription, ISNULL(dbo.WorkOrderTable.DeliveredDate,dbo.WorkOrderTable.DeliveryDate) as DeliveryDate, dbo.WorkOrderTable.MaxServiceCost, dbo.WorkOrderTable.PaymentStatus, dbo.WorkOrderTable.IMEI, 
                         dbo.WorkOrderTable.WorkCode, dbo.WorkOrderTable.StatusColour, dbo.WorkOrderTable.BranchID, dbo.UserJobCost.UserID
FROM            dbo.WorkOrderTable LEFT OUTER JOIN
                         dbo.UserJobCost ON dbo.WorkOrderTable.ID = dbo.UserJobCost.JobID RIGHT OUTER JOIN
                         dbo.StaffMaster ON dbo.UserJobCost.UserID = dbo.StaffMaster.ID
WHERE(dbo.UserJobCost.UserID = @UserID)";

            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<UserWiseJobModel>(query, param);


                return result;

            }

        }

        public async Task<IEnumerable<UserWiseTotalJobCostModel>> GetUserWiseJobCost(BranchDateParam Parm)
        {
            using (var db = GetConnection())
            {
                DynamicParameters param = new DynamicParameters();

                param.Add("@BranchID", Parm.BranchID);
                param.Add("@FromDate", Parm.FromDate);
                param.Add("@ToDate", Parm.ToDate);
                var result = await db.QueryAsync<UserWiseTotalJobCostModel>("GetUserWiseJobCost", param, null, null, CommandType.StoredProcedure);

                return result;
            }
        }

        public async Task<string> UpdateUserJobCost(UserJobCostParams parm)
        {

            try
            {
                if (parm == null) return null;
                DynamicParameters param = new DynamicParameters();
                param.Add("@UpdateJobCost", (parm.jobsList), DbType.Object, ParameterDirection.Input, -1);
                param.Add("@UserWiseJobsJson", (parm.JobsListJson), DbType.String, ParameterDirection.Input, -1);

                using (var Connection = GetConnection())
                {
                    var result = await Connection.ExecuteScalarAsync<string>("UpdateUserJobCost", param, null, null, CommandType.StoredProcedure);
                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        public async Task<IEnumerable<BannerImagesModel>> GetBannerImages(BannerParams Params)
        {

            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchID", Params.BranchId, DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@BannerFor", Params.BannerFor, DbType.String, ParameterDirection.Input, -1);
            using (var Connection = GetConnection())
            {
                var result = await Connection.QueryAsync<BannerImagesModel>("GetBannerImages", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<string> UpdateUsageInvoicePaymentStatus(UsageInvoicePaymentParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchID", parm.BranchID, DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@BranchName", parm.BranchName, DbType.String, ParameterDirection.Input, -1);
            param.Add("@Amount", parm.Amount, DbType.Double, ParameterDirection.Input, -1);
            param.Add("@CreatedBy", parm.CreatedBy, DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@LastPaidDate", DateTimeOffset.Now.ToUnixTimeSeconds(), DbType.Int64, ParameterDirection.Input, -1);
            param.Add("@PaymentMonth", parm.PaymentMonth, DbType.String, ParameterDirection.Input, -1);




            using (var Connection = GetConnection())
            {
                var result = await Connection.ExecuteScalarAsync<string>("UpdateUsageInvoicePaymentStatus", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }



        #endregion

        #region Subscription Related

        public async Task<IEnumerable<SubscribedFeaturesModel>> GetSubscriptionDataByBranchId(int branchId)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchId", branchId);
            string query = @"select [SubsriptionSettings] from BranchMaster where BranchMaster.ID=@BranchId";

            using (var db = GetConnection())
            {
                var result = await db.QueryFirstOrDefaultAsync<string>(query, param);

                return JsonConvert.DeserializeObject<IEnumerable<SubscribedFeaturesModel>>(result);


            }


        }

        public async Task<string> UpdateUsageForSubscription(UsageParam usageParm)
        {
            using (var db = GetConnection())
            {
                DynamicParameters param = new DynamicParameters();
                param.Add("@BranchId", usageParm.BranchId);

                param.Add("@SubscriptionName", usageParm.SubscriptionName);
                param.Add("@CreatedBy", usageParm.CreatedBy);
                var result = await db.QueryFirstOrDefaultAsync<string>("UpdateUsageForSubscription", param, null, null, CommandType.StoredProcedure);
                return result;
            }

        }

        public async Task<string> UpdateMonthlyUsageForSubscripion(UsageParam usageParm)
        {
            using (var db = GetConnection())
            {
                DynamicParameters param = new DynamicParameters();
                param.Add("@BranchId", usageParm.BranchId);

                param.Add("@SubscriptionForMonth", usageParm.SubscriptionForMonth);
                param.Add("@CreatedBy", usageParm.CreatedBy);
                var result = await db.QueryFirstOrDefaultAsync<string>("UpdateMonthlyUsageForSubscripion", param, null, null, CommandType.StoredProcedure);
                return result;
            }

        }
        public async Task<IEnumerable<ThirdPartyBillingUsageDetailsParm>> GetUsageDetailsBranchId(int branchId, string subscriptionForMonth)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchId", branchId);
            string query = @"select BranchId,ProductId,UsedCount,SubscriptionType,SubscriptionName from SubscriptionDetails where SubscriptionDetails.BranchId=" + branchId + " And SubscriptionDetails.SubscriptionForMonth='" + subscriptionForMonth + "'";

            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<ThirdPartyBillingUsageDetailsParm>(query, param);

                return result;


            }


        }


        public async Task<WhatsAppApiTemplateParams> GetWhatsAppSettings(int BranchId)
        {
            using (var db = GetConnection())
            {
                DynamicParameters param = new DynamicParameters();
                param.Add("@BranchId", BranchId);
                var result = await db.QueryFirstOrDefaultAsync<string>("GetWhatsAppSettings", param, null, null, CommandType.StoredProcedure);
                WhatsAppApiTemplateParams whatsAppApiTemplateParams = JsonConvert.DeserializeObject<WhatsAppApiTemplateParams>(result);
                return whatsAppApiTemplateParams;
            }

        }
        public async Task<bool> CheckIfBillGeneratedForCurrentMonth(string billForMonth)
        {
            using (var db = GetConnection())
            {
                string query = @"SELECT COUNT(*) FROM ServicenearBills WHERE BillForMonth = @BillForMonth";
                int count = await db.ExecuteScalarAsync<int>(query, new { BillForMonth = billForMonth });
                return count > 0;
            }
        }

        public async Task<IEnumerable<ServicenearBillModel>> GetBillsByBranchId(int branchId)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchId", branchId);
            string query = @"select BillForMonth,BillAmount,IsPaid from ServicenearBills where ServicenearBills.BranchId=@BranchId";

            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<ServicenearBillModel>(query, param);

                return result;


            }


        }

        public async Task<IEnumerable<WorkOrderEditDTO>> GetWorkOrderIDsForBulkUpdate(string fromWorkStatus, int branchId)
        {

            string query = @"select * from WorkOrderTable where (BranchID=" + branchId + " OR ForCompany=" + branchId + ") and WorkStatus in('" + fromWorkStatus + "')";

            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<WorkOrderEditDTO>(query);

                return result;


            }


        }

        #endregion


    }

}
