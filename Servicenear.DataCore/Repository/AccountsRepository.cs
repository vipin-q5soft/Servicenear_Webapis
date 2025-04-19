
using Dapper;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Servicenear.Data.Infrastructure;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Servicenear.DataCore.Repository
{
    public class AccountsRepository : ConnectionBase, IAccountRepositroy
    {

        public AccountsRepository(IConfiguration configuration) : base(configuration)
        {

        }

        public AccountsRepository(string connectionString) : base(connectionString)
        {

        }
        //public AccountsRepository(IDbConnection Connection) : base(Connection)
        //{

        //}
        public async Task<IEnumerable<NotPaidWorkOrderModel>> GetNotPaidWorkOrders(int BranchID)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@branchID", Convert.ToInt32(BranchID));
            string query = @"SELECT        Manufacture + ' - '+ModelName+' - ' + WorkCode as Manufacture, ShopName,MaxServiceCost,PaymentStatus,PartialPayment,ID,IMEI, ModelName , (SELECT REPLACE (REPLACE(REPLACE(WorkDescription, '""', ''), '[', ''), ']', '')) as WorkDescription, WorkStatus, CreatedOn, DeliveryDate, ContactPerson + ' : ' + ContactNo AS ContactPerson,StatusColour,UpdatedOn as LastChangedDate      FROM            dbo.WorkOrderTable WHERE  dbo.WorkOrderTable.IsActive=1 AND paymentStatus!='Paid' AND dbo.WorkOrderTable.BranchID=@branchID";

            //select ID,WorkCode,MaxServiceCost,PaymentStatus,PartialPayment from workordertable where paymentStatus!='Paid' and BranchID=@branchID";

            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<NotPaidWorkOrderModel>(query, param);

                return result;
            }


        }

        public async Task<IEnumerable<NotPaidWorkOrderModel>> GetWorkOrdersForShopReceived(int BranchID)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@branchID", Convert.ToInt32(BranchID));

            string query = @"SELECT        Manufacture + ' - '+ModelName+' - ' + WorkCode as Manufacture, WorkCode,ShopName,MaxServiceCost,PaymentStatus,BranchID,PartialPayment,ID,IMEI, ModelName , (SELECT REPLACE (REPLACE(REPLACE(WorkDescription, '""', ''), '[', ''), ']', '')) as WorkDescription, WorkStatus, CreatedOn, DeliveryDate, ContactPerson + ' : ' + ContactNo AS ContactPerson,StatusColour,UpdatedOn as LastChangedDate      FROM            dbo.WorkOrderTable WHERE  dbo.WorkOrderTable.IsActive=1 AND dbo.WorkOrderTable.BranchID=@branchID AND (dbo.WorkOrderTable.WorkStatus='Completed' OR dbo.WorkOrderTable.WorkStatus='On Delivery Route')";

            //select ID,WorkCode,MaxServiceCost,PaymentStatus,PartialPayment from workordertable where paymentStatus!='Paid' and BranchID=@branchID";

            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<NotPaidWorkOrderModel>(query, param);

                return result;
            }


        }
        public async Task<IEnumerable<NotPaidWorkOrderModel>> GetWorkOrdersForReciept(int BranchID, int ParentBranchID)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@branchID", Convert.ToInt32(BranchID));
            param.Add("@ParentBranchID", Convert.ToInt32(ParentBranchID));
            string query = @"SELECT        Manufacture + ' - '+ModelName+' - ' + WorkCode as Manufacture, 
                             WorkCode,ShopName,MaxServiceCost,PaymentStatus,BranchID,PartialPayment,ID,IMEI,
                             ModelName ,
                             (SELECT REPLACE (REPLACE(REPLACE(WorkDescription, '""', ''), '[', ''), ']', '')) as WorkDescription,
                             WorkStatus, CreatedOn, DeliveryDate, ContactPerson + ' : ' + ContactNo AS ContactPerson,
                             StatusColour,UpdatedOn as LastChangedDate FROM dbo.WorkOrderTable 
                             WHERE  dbo.WorkOrderTable.IsActive=1 AND 
                             dbo.WorkOrderTable.BranchID=@branchID AND 
                             dbo.WorkOrderTable.ForCompany=@ParentBranchID AND 
                             dbo.WorkOrderTable.WorkStatus='Shop Received' AND 
                             (dbo.WorkOrderTable.PaymentStatus='Not Paid' OR 
                             dbo.WorkOrderTable.PaymentStatus='Partial')";

            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<NotPaidWorkOrderModel>(query, param);

                return result;
            }


        }



        public async Task<IEnumerable<LedgerModel>> GetAccountsLedgersByBranch(BranchParms parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@branchID", Convert.ToInt32(parm.BranchID));
            string query = @"SELECT [ID],[LedgerGroupID],[LedgerGroup],[Ledger] FROM [dbo].[AccountsLedger] Where BranchID=@branchID";

            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<LedgerModel>(query, param);

                return result;
            }


        }

        public async Task<OutStandingAndIncomeModel> GetOutStatdingAndIncome(SearchParms parms)
        {
            OutStandingAndIncomeModel outstandingAndIncomeObj = new OutStandingAndIncomeModel();
            DynamicParameters param = new DynamicParameters();
            param.Add("@branchID", parms.BranchID);
            //string query = @"select sum(Credit)-sum(debit) as OutStanding from accountsentry 
            //                 where LedgerName='OutStanding' And BranchID=@branchID";
            string query = "";
            if (!parms.IsShop)
                query = @"select sum(Credit)-sum(debit) as OutStanding from accountsentry where LedgerName='OutStanding' And (FromID=@branchID OR ToID=@branchID) AND IsActive=1";
            else
                query = "select -(ISNULL(Sum(maxservicecost),0)-ISNULL(Sum(PartialPayment),0)) from workordertable where branchid=@branchID and WorkStatus='Shop Received' and (PaymentStatus='Not Paid' or PaymentStatus='Partial')And IsActive=1";
            //query = "select sum(Credit)-sum(debit) as OutStanding from accountsentry where (FromID=@branchID OR ToID=@branchID) AND LedgerName='Revenue'  AND IsActive=1";

            using (var db = GetConnection())
            {
                var OutStatnding = await db.ExecuteScalarAsync(query, param);
                outstandingAndIncomeObj.OutStanding = Convert.ToDecimal(OutStatnding);
            }

            if (!parms.IsShop)
            {
                //query = @"select sum(Credit)-sum(debit) from accountsentry Where BranchID=@branchID and  (dbo.AccountsEntry.LedgerName='Sales' or dbo.AccountsEntry.LedgerName='Revenue')  and (dbo.AccountsEntry.FromType='Sales' or dbo.AccountsEntry.FromType='Revenue')";
                query = "select sum(amount) from accountsreceipt Where BranchID=@branchID and IsActive=1";
                query += " AND (CONVERT(DATE, dbo.accountsreceipt.CreatedOn) between CONVERT(DATE, '" + Convert.ToDateTime(parms.FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(parms.ToDate).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";

            }
            else
            {
                query = @"SELECT  sum(dbo.AccountsEntry.Credit) FROM           dbo.AccountsEntry
              WHERE IsActive=1 and (dbo.AccountsEntry.ToType = 'Receipt') AND(dbo.AccountsEntry.ToID =  " + parms.BranchID + ")";



                query += " AND (CONVERT(DATE, dbo.AccountsEntry.CreatedOn) between CONVERT(DATE, '" + Convert.ToDateTime(parms.FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(parms.ToDate).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";

            }



            using (var db = GetConnection())
            {
                var income = await db.ExecuteScalarAsync(query, param);
                outstandingAndIncomeObj.Income = Convert.ToDecimal(income);
            }
            return outstandingAndIncomeObj;
        }
        public async Task<LedgerModel> GetAccountsLedgerByID(AccountsLedgerIDParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@ID", Convert.ToInt32(parm.ID));
            string query = @"SELECT [ID],[LedgerGroupID],[LedgerGroup],[Ledger] FROM [dbo].[AccountsLedger] Where ID=@ID";

            using (var db = GetConnection())
            {
                var result = await db.QueryFirstOrDefaultAsync<LedgerModel>(query, param);

                return result;
            }


        }
        public async Task<string> ManageAccountLedger(LedgerParams ledgerParms)
        {

            try
            {

                if (ledgerParms == null) return "Failed";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ID", ledgerParms.ID, DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@Ledger", ledgerParms.Ledger, DbType.String, ParameterDirection.Input, -1);
                param.Add("@LedgerGroup", ledgerParms.LedgerGroup, DbType.String, ParameterDirection.Input, -1);
                param.Add("@LedgerGroupID", ledgerParms.LedgerGroupID, DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@BranchID", ledgerParms.BranchID, DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@CreatedBy", ledgerParms.CreatedBy, DbType.Int32, ParameterDirection.Input, -1);

                param.Add("@CreatedOn", DateTime.Now, DbType.DateTime, ParameterDirection.Input, -1);
                param.Add("@IsVisible", ledgerParms.IsVisible, DbType.String, ParameterDirection.Input, -1);

                using (var db = GetConnection())
                {
                    var result = await db.ExecuteScalarAsync("CreateAccountsLedger", param, null, null, CommandType.StoredProcedure);

                    return result.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                //   return ex.Message;
                throw;
            }
        }

        public async Task<string> ManageAccountsEntry(AccountsEntryParam ledgerParms)
        {

            try
            {
                if (ledgerParms == null) return "Failed";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ID", ledgerParms.ID, DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@LedgerID", ledgerParms.LedgerID, DbType.String, ParameterDirection.Input, -1);
                param.Add("@LedgerName", ledgerParms.LedgerName, DbType.String, ParameterDirection.Input, -1);
                param.Add("@Type", ledgerParms.Type, DbType.String, ParameterDirection.Input, -1);
                param.Add("@Date", ledgerParms.Date, DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@Credit", ledgerParms.Credit, DbType.String, ParameterDirection.Input, -1);
                param.Add("@Debit", ledgerParms.Debit, DbType.String, ParameterDirection.Input, -1);
                param.Add("@Narrattion", ledgerParms.Narrattion, DbType.String, ParameterDirection.Input, -1);
                param.Add("@InVoiceID", ledgerParms.InVoiceID, DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@FromID", ledgerParms.FromID, DbType.String, ParameterDirection.Input, -1);
                param.Add("@FromType", ledgerParms.FromType, DbType.String, ParameterDirection.Input, -1);
                param.Add("@ToID", ledgerParms.ToID, DbType.String, ParameterDirection.Input, -1);
                param.Add("@ToType", ledgerParms.ToType, DbType.String, ParameterDirection.Input, -1);
                param.Add("@BranchID", ledgerParms.BranchID, DbType.String, ParameterDirection.Input, -1);
                param.Add("@CreatedBy", ledgerParms.CreatedBy, DbType.String, ParameterDirection.Input, -1);

                param.Add("@CreatedOn", DateTime.Now, DbType.DateTime, ParameterDirection.Input, -1);


                using (var db = GetConnection())
                {
                    var result = await db.ExecuteScalarAsync("InsertAccountEntry", param, null, null, CommandType.StoredProcedure);

                    return result.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                //   return ex.Message;
                throw;
            }
        }
        public async Task<IEnumerable<AccountsEntryModel>> GetAccountsEntries(BranchParms parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@branchID", Convert.ToInt32(parm.BranchID));
            string query = @"SELECT [ID],[LedgerID],[LedgerName],[Type],[Date],[Credit],[Debit],[Narrattion],[InVoiceID],[FromID],[FromType],[ToID],[ToType],[BranchID] FROM [dbo].[AccountsEntry] Where BranchID=@branchID";

            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<AccountsEntryModel>(query, param);

                return result;
            }


        }
        public async Task<AccountsEntryModel> GetAccountsEntriyByID(AccountEntryIDParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@ID", Convert.ToInt32(parm.ID));
            string query = @"SELECT [ID],[LedgerID],[LedgerName],[Type],[Date],[Credit],[Debit],[Narrattion],[InVoiceID],[FromID],[FromType],[ToID],[ToType],[BranchID] FROM [dbo].[AccountsEntry] Where ID=@ID";

            using (var db = GetConnection())
            {
                var result = await db.QueryFirstOrDefaultAsync<AccountsEntryModel>(query, param);

                return result;
            }


        }

        public async Task<string> ManageInvoiceEntry(AccountsInvoiceParams invoiceParams)
        {
            try
            {
                if (invoiceParams == null) return "Failed";

                DynamicParameters param = new DynamicParameters();
                param.Add("@ID", invoiceParams.ID, DbType.Int32, ParameterDirection.Input, -1);
                //param.Add("@LedgerID", invoiceParams.LedgerID, DbType.String, ParameterDirection.Input, -1);
                param.Add("@Date", DateTime.Now, DbType.DateTime, ParameterDirection.Input, -1);
                param.Add("@Type", invoiceParams.Type, DbType.String, ParameterDirection.Input, -1);
                param.Add("@Amount", invoiceParams.Amount, DbType.Double, ParameterDirection.Input, -1);
                param.Add("@Narration", invoiceParams.Narration, DbType.String, ParameterDirection.Input, -1);
                param.Add("@JobIDs", invoiceParams.JobIDS, DbType.String, ParameterDirection.Input, -1);
                param.Add("@JobDetails", invoiceParams.JobDetails, DbType.String, ParameterDirection.Input, -1);
                param.Add("@BranchID", invoiceParams.BranchID, DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@ShopID", invoiceParams.ShopID, DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@CreatedBy", invoiceParams.CreatedBy, DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@CreatedOn", DateTime.Now, DbType.DateTime, ParameterDirection.Input, -1);
                using (var db = GetConnection())
                {
                    var result = await db.ExecuteScalarAsync("InsertAccountInvoice", param, null, null, CommandType.StoredProcedure);
                    return result.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                //   return ex.Message;
                throw;
            }
        }
        public async Task<string> UpdateInvoiceOrders(string JobIDs, int UpdatedBy)
        {
            string[] workOrders = JobIDs.Split(',');
            DynamicParameters param = new DynamicParameters();
            DataTable WorkOrdersDT = await getWorkOrdersDT(workOrders, UpdatedBy);
            param.Add("@UpdateWork", WorkOrdersDT, DbType.Object, ParameterDirection.Input, -1);
            using (var db = GetConnection())
            {
                var result = await db.ExecuteScalarAsync("UpdateInvoiceOrders", param, null, null, CommandType.StoredProcedure);
                return result.ToString();
            }

        }
        private async Task<DataTable> getWorkOrdersDT(string[] parms, int UpdatedBy)
        {
            DataTable WorkOrderDT = new DataTable();
            WorkOrderDT.TableName = "WorkOrders";
            WorkOrderDT.Columns.Add("ID");
            WorkOrderDT.Columns.Add("WorkID");
            WorkOrderDT.Columns.Add("UpdatedOn");
            WorkOrderDT.Columns.Add("UpdatedBy");
            WorkOrderDT.Columns.Add("CurrentFieldData");

            int i = 1;
            foreach (string workOrder in parms)
            {
                DataRow workOrderDr = WorkOrderDT.NewRow();
                string query = @"SELECT * from [WorkOrderTable] where ID=" + workOrder;
                workOrderDr["ID"] = i;
                workOrderDr["WorkID"] = workOrder;
                workOrderDr["UpdatedOn"] = DateTime.Now;
                workOrderDr["UpdatedBy"] = UpdatedBy;
                using (var Connection = GetConnection())
                {
                    IEnumerable<object> CurrentFieldData = await Connection.QueryAsync<object>(query);
                    workOrderDr["CurrentFieldData"] = JsonConvert.SerializeObject(CurrentFieldData);
                }


                WorkOrderDT.Rows.Add(workOrderDr);
                i++;
            }

            return WorkOrderDT;
        }
        public async Task<string> ManageRecieptEntry(AccountsRecieptParams invoiceParams)
        {
            try
            {
                if (invoiceParams == null) return "Failed";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ID", invoiceParams.ID, DbType.Int32, ParameterDirection.Input, -1);

                param.Add("@Date", DateTime.Now, DbType.DateTime, ParameterDirection.Input, -1);
                param.Add("@Type", invoiceParams.Type, DbType.String, ParameterDirection.Input, -1);
                param.Add("@Amount", invoiceParams.Amount, DbType.Double, ParameterDirection.Input, -1);
                param.Add("@Narration", invoiceParams.Narration, DbType.String, ParameterDirection.Input, -1);
                param.Add("@JobIDs", invoiceParams.JobIDS, DbType.String, ParameterDirection.Input, -1);
                param.Add("@JobDetails", JsonConvert.SerializeObject(invoiceParams.JobDetails), DbType.String, ParameterDirection.Input, -1);
                param.Add("@InvoiceNumbers", invoiceParams.InvoiceNumbers, DbType.String, ParameterDirection.Input, -1);
                param.Add("@BranchID", invoiceParams.BranchID, DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@ShopID", invoiceParams.ShopID, DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@CreatedBy", invoiceParams.CreatedBy, DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@CreatedOn", DateTime.Now, DbType.DateTime, ParameterDirection.Input, -1);
                using (var db = GetConnection())
                {
                    var result = await db.ExecuteScalarAsync("InsertAccountReciept", param, null, null, CommandType.StoredProcedure);
                    return result.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                //   return ex.Message;
                throw;
            }
        }
        public async Task<string> UpdateRecieptOrders(List<JobDetailsModel> JobIDDetails, int UpdatedBy)
        {
            //string[] workOrders = JobIDs.Split(',');
            DynamicParameters param = new DynamicParameters();
            DataTable WorkOrdersDT = await getWorkRecieptOrdersDT(JobIDDetails, UpdatedBy);
            param.Add("@UpdateWork", WorkOrdersDT, DbType.Object, ParameterDirection.Input, -1);
            using (var db = GetConnection())
            {
                var result = await db.ExecuteScalarAsync("UpdateReceiptOrders", param, null, null, CommandType.StoredProcedure);
                return result.ToString();
            }

        }
        private async Task<DataTable> getWorkRecieptOrdersDT(List<JobDetailsModel> JobIDDetails, int UpdatedBy)
        {
            DataTable WorkOrderDT = new DataTable();
            WorkOrderDT.TableName = "WorkOrders";
            WorkOrderDT.Columns.Add("ID");
            WorkOrderDT.Columns.Add("WorkID");
            WorkOrderDT.Columns.Add("PaymentStatus");
            WorkOrderDT.Columns.Add("PartialPayment");
            WorkOrderDT.Columns.Add("UpdatedOn");
            WorkOrderDT.Columns.Add("UpdatedBy");
            WorkOrderDT.Columns.Add("CurrentFieldData");


            int i = 1;
            // float Balance= 0;
            foreach (JobDetailsModel workOrder in JobIDDetails)
            {
                DataRow workOrderDr = WorkOrderDT.NewRow();
                string query = @"SELECT * from [WorkOrderTable] where ID=" + workOrder.JobId;
                workOrderDr["ID"] = i;
                workOrderDr["WorkID"] = workOrder.JobId;
                workOrderDr["PartialPayment"] = workOrder.JobCost;


                if (workOrder.IsPartial)
                    workOrderDr["PaymentStatus"] = "Partial";
                else
                    workOrderDr["PaymentStatus"] = "Paid";

                workOrderDr["UpdatedOn"] = DateTime.Now;
                workOrderDr["UpdatedBy"] = UpdatedBy;
                using (var Connection = GetConnection())
                {
                    IEnumerable<object> CurrentFieldData = await Connection.QueryAsync<object>(query);

                    workOrderDr["CurrentFieldData"] = JsonConvert.SerializeObject(CurrentFieldData);
                }


                WorkOrderDT.Rows.Add(workOrderDr);
                i++;
            }

            return WorkOrderDT;
        }
        public async Task<IEnumerable<IncomeListModel>> GetIncomeList(SearchParms parms)
        {

            string query = @"SELECT        dbo.AccountsReceipt.Amount, (select [dbo].fn_GetWorkCodes(dbo.AccountsReceipt.JobsIDs)) as JobsIDs,dbo.AccountsReceipt.JobDetails, dbo.BranchMaster.BranchName, dbo.AccountsReceipt.CreatedOn as CollectedOn,dbo.StaffMaster.Name AS CollectedBy,(select top 1 Name from staffmaster where BranchID=dbo.AccountsReceipt.BranchID) as AdminName
                FROM            dbo.AccountsReceipt LEFT OUTER JOIN
                         dbo.StaffMaster ON dbo.AccountsReceipt.CreatedBy = dbo.StaffMaster.ID LEFT OUTER JOIN
                         dbo.BranchMaster ON dbo.AccountsReceipt.BranchID = dbo.BranchMaster.ID WHERE        (dbo.AccountsReceipt.IsActive =1) AND      (dbo.AccountsReceipt.BranchID = " + parms.BranchID + ")";


            if (Convert.ToBoolean(parms.IsDateChecked))
            {
                query += " AND (CONVERT(DATE, dbo.AccountsReceipt.CreatedOn) between CONVERT(DATE, '" + Convert.ToDateTime(parms.FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(parms.ToDate).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";
            }

            query += " ORDER BY dbo.AccountsReceipt.CreatedOn Desc";


            //  parms.FixUp();
            //     string query = @"SELECT CASE WHEN  (dbo.AccountsEntry.LedgerName='Revenue' and dbo.AccountsEntry.FromType='Receipt')
            //        THEN (dbo.AccountsEntry.Credit-dbo.AccountsEntry.Debit)
            //        ELSE  (dbo.AccountsEntry.Debit-dbo.AccountsEntry.Credit)
            //END as Amount,  dbo.AccountsEntry.Debit,dbo.AccountsEntry.Credit,(select [dbo].fn_GetWorkCodesFromReceipt(dbo.AccountsEntry.InvoiceID)) as JobsIDs, dbo.BranchMaster.BranchName,
            // dbo.AccountsEntry.CreatedOn as CollectedOn,   StaffMaster_1.Name AS CollectedBy,
            //                      (SELECT TOP (1) Name FROM dbo.StaffMaster WHERE (BranchID = dbo.AccountsEntry.BranchID)) AS AdminName,dbo.AccountsEntry.CreatedOn, dbo.AccountsEntry.Narrattion, dbo.AccountsEntry.InVoiceID, 
            //	dbo.AccountsEntry.BranchID,dbo.AccountsEntry.LedgerName,dbo.AccountsEntry.FromType FROM dbo.BranchMaster RIGHT OUTER JOIN
            //                  dbo.StaffMaster AS StaffMaster_1 RIGHT OUTER JOIN dbo.AccountsEntry ON StaffMaster_1.ID = dbo.AccountsEntry.CreatedBy ON dbo.BranchMaster.ID = dbo.AccountsEntry.BranchID WHERE        
            //                     ((dbo.AccountsEntry.LedgerName='Sales' or dbo.AccountsEntry.LedgerName='Revenue')
            // and   (dbo.AccountsEntry.FromType='Receipt' or dbo.AccountsEntry.FromType='Order Return' or dbo.AccountsEntry.FromType='Sales') )
            // and  (dbo.AccountsEntry.BranchID = " + parms.BranchID + ")  order by AccountsEntry.id desc ";
            /*(dbo.AccountsEntry.LedgerName = 'Sales') and*/

            //if (Convert.ToBoolean(parms.IsDateChecked))
            //{
            //    query += " AND (CONVERT(DATE, dbo.AccountsEntry.CreatedOn) between CONVERT(DATE, '" + Convert.ToDateTime(parms.FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(parms.ToDate).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";
            //}

            //query += " ORDER BY dbo.AccountsEntry.CreatedOn Desc";
            //  query += " OFFSET " + parms.Skip + "ROWS";
            //  query += " FETCH NEXT " + parms.Take + " ROWS ONLY;";



            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<IncomeListModel>(query);
                return result;
            }
        }
        public async Task<IEnumerable<OutStandingList>> GetOutStandingList(int BranchID)
        {


            //            string query = @"SELECT        dbo.BranchMaster.BranchName, dbo.AccountsEntry.LedgerName, Sum(dbo.AccountsEntry.Credit)- Sum(dbo.AccountsEntry.Debit) as Amount, dbo.AccountsEntry.BranchID, dbo.BranchMaster.Place
            //,(select top 1 Name from staffmaster where BrancHID=dbo.AccountsEntry.ToID) as AdminName
            //FROM            dbo.BranchMaster RIGHT OUTER JOIN
            //                         dbo.AccountsEntry ON dbo.BranchMaster.ID = dbo.AccountsEntry.ToID
            //WHERE        (dbo.AccountsEntry.BranchID = " + parms.BranchID + ") And LedgerName='OutStanding'";


            //            if (Convert.ToBoolean(parms.IsDateChecked))
            //            {
            //                query += " AND (CONVERT(DATE, dbo.AccountsEntry.CreatedOn) between CONVERT(DATE, '" + Convert.ToDateTime(parms.FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(parms.ToDate).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";
            //            }

            //            query += " Group By  dbo.BranchMaster.BranchName, dbo.AccountsEntry.LedgerName,dbo.AccountsEntry.BranchID,dbo.BranchMaster.Place,dbo.AccountsEntry.ToID";
            //            //  query += " OFFSET " + parms.Skip + "ROWS";
            //            //  query += " FETCH NEXT " + parms.Take + " ROWS ONLY;";

            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchID", BranchID);
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<OutStandingList>("GetShopOutStandingAmount", param, null, null, CommandType.StoredProcedure);
                return result;
            }

            //using (var db = GetConnection())
            //{
            //    var result = await db.QueryAsync<OutStandingList>(query);
            //    return result;
            //}
        }
        public async Task<string> GetWorkCodes(string workId)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@ID", Convert.ToInt32(workId));
            string query = @"select workcode from workordertable where id=@ID";

            using (var db = GetConnection())
            {
                var result = await db.QueryFirstOrDefaultAsync<string>(query, param);

                return result;
            }


        }

        public async Task<string> GetOutStandingAmount(int BranchID, int ShopID)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchID", BranchID);
            param.Add("@ShopID", ShopID);
            string query = @"select Sum(Credit-Debit) as amount from accountsentry where (ToID =@ShopID OR FromID=@ShopID) And LedgerName='OutStanding'";
            using (var db = GetConnection())
            {
                var result = await db.ExecuteScalarAsync(query, param);
                return result != null ? result.ToString() : "0";
            }
        }

        public async Task<IEnumerable<NotPaidWorkOrderModel>> GetIncomeJobsList(string JobIds, int BranchID)
        {
            string[] jobs = JobIds.Split(',');
            string JobsID = "";
            foreach (string a in jobs)
            {
                if (a != "")
                {
                    if (JobsID != "")
                        JobsID += ",'" + a + "'";
                    else
                        JobsID += "'" + a + "'";
                }
            }
            DynamicParameters param = new DynamicParameters();
            param.Add("@JobIds", JobsID);
            param.Add("@BranchID", BranchID);
            string query = @"SELECT        Manufacture + ' - '+ModelName+' - ' + WorkCode as Manufacture, ShopName,MaxServiceCost,PaymentStatus, MaxServiceCost as PartialPayment,ID,IMEI, ModelName , (SELECT REPLACE (REPLACE(REPLACE(WorkDescription, '""', ''), '[', ''), ']', '')) as WorkDescription, WorkStatus, CreatedOn, DeliveryDate, ContactPerson + ' : ' + ContactNo AS ContactPerson,StatusColour,UpdatedOn as LastChangedDate      FROM            dbo.WorkOrderTable WHERE  dbo.WorkOrderTable.IsActive=1 AND dbo.WorkOrderTable.workcode in (" + JobsID + ") and (dbo.WorkOrderTable.BranchID=" + BranchID + " or dbo.WorkOrderTable.ForCompany=" + BranchID + ")";

            //select ID,WorkCode,MaxServiceCost,PaymentStatus,PartialPayment from workordertable where paymentStatus!='Paid' and BranchID=@branchID";

            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<NotPaidWorkOrderModel>(query);

                return result;
            }


        }

        public async Task<IEnumerable<ShopOutstandingList>> GetShopOutStandingJobsList(int ShopID)
        {

            DynamicParameters param = new DynamicParameters();
            param.Add("@ShopID", ShopID);
            string query = @"SELECT        dbo.WorkOrderTable.Manufacture + ' - ' + dbo.WorkOrderTable.ModelName + ' - ' + dbo.WorkOrderTable.WorkCode AS Manufacture,dbo.WorkOrderTable.WorkCode, dbo.WorkOrderTable.ShopName, dbo.WorkOrderTable.MaxServiceCost,  dbo.WorkOrderTable.AdvanceServiceCost,dbo.WorkOrderTable.PaymentStatus, (dbo.WorkOrderTable.MaxServiceCost- dbo.WorkOrderTable.PartialPayment) as PartialPayment, dbo.WorkOrderTable.IMEI, dbo.WorkOrderTable.ModelName,
                             (SELECT        REPLACE(REPLACE(REPLACE(dbo.WorkOrderTable.WorkDescription, '""', ''), '[', ''), ']', '') AS Expr1) AS WorkDescription, dbo.WorkOrderTable.WorkStatus, dbo.WorkOrderTable.CreatedOn, 
                         dbo.WorkOrderTable.ContactPerson + ' : ' + dbo.WorkOrderTable.ContactNo AS ContactPerson, dbo.WorkOrderTable.StatusColour,dbo.WorkOrderTrack.CreatedOn AS ShopReceivedDate
FROM            dbo.WorkOrderTable LEFT OUTER JOIN
                         dbo.WorkOrderTrack ON dbo.WorkOrderTable.ID = dbo.WorkOrderTrack.WorkID
WHERE        (dbo.WorkOrderTable.IsActive = 1) AND (PaymentStatus='Not Paid' or PaymentStatus='Partial') AND (dbo.WorkOrderTable.BranchID = " + ShopID + ") AND (dbo.WorkOrderTable.WorkStatus = 'Shop Received') Order By  dbo.WorkOrderTable.CreatedOn";

            //select ID,WorkCode,MaxServiceCost,PaymentStatus,PartialPayment from workordertable where paymentStatus!='Paid' and BranchID=@branchID";

            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<ShopOutstandingList>(query, param);

                return result;
            }


        }

        public async Task<IEnumerable<ShopPaymentModel>> GetPaymentDetailsForShop(SearchParms parms)
        {
            //  parms.FixUp();
            string query = @"SELECT        dbo.StaffMaster.Name AS CollectedBy, (select [dbo].[fn_GetWorkCodes](dbo.AccountsReceipt.JobsIDs)) as JobsIDs,(select [dbo].[fn_GetWorkOrderCount]( dbo.AccountsReceipt.JobsIDs)) as NoOfJobs, dbo.AccountsReceipt.Amount, dbo.AccountsReceipt.CreatedOn AS CollectedOn, dbo.AccountsEntry.ToType, dbo.AccountsEntry.ToID
              FROM            dbo.AccountsReceipt RIGHT OUTER JOIN
                         dbo.StaffMaster ON dbo.AccountsReceipt.CreatedBy = dbo.StaffMaster.ID RIGHT OUTER JOIN
                         dbo.AccountsEntry ON dbo.AccountsReceipt.ID = dbo.AccountsEntry.InVoiceID
              WHERE        (dbo.AccountsEntry.ToType = 'Receipt') AND (dbo.AccountsEntry.ToID = " + parms.BranchID + ")";


            if (Convert.ToBoolean(parms.IsDateChecked))
            {
                query += " AND (CONVERT(DATE, dbo.AccountsReceipt.CreatedOn) between CONVERT(DATE, '" + Convert.ToDateTime(parms.FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(parms.ToDate).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";
            }

            query += " Group By dbo.AccountsReceipt.JobsIDs,dbo.StaffMaster.Name,dbo.AccountsReceipt.Amount,dbo.AccountsReceipt.CreatedOn,dbo.AccountsEntry.ToType, dbo.AccountsEntry.ToID ORDER BY dbo.AccountsReceipt.CreatedOn Desc";
            //  query += " OFFSET " + parms.Skip + "ROWS";
            //  query += " FETCH NEXT " + parms.Take + " ROWS ONLY;";



            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<ShopPaymentModel>(query);
                return result;
            }
        }
        public async Task<IEnumerable<MonthlyOrderModel>> GetMonthlyOrderReport(int BranchID)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchID", BranchID);
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<MonthlyOrderModel>("MonthlyOrderReport", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }

        #region Shop Specifc Account 
        public async Task<OutStandingAndIncomeModel> GetShopOutstandingAndPaid(int shopId)
        {

            if (shopId < 1)
                throw new ArgumentNullException("Shop id is null or empty");

            string parentQuery = @"SELECT ParentBranchId from ShopMaster
                                   where Id = (SELECT ShopId from BranchMaster where Id = @ShopId)";

            string fullquery = @"select Sum(Credit) from AccountsEntry 
                                 where BranchID = @CompanyId and LedgerName = 'Revenue'
                                 and(ToID = @ShopId);
                                 select Sum(Credit) - SUM(Debit) from AccountsEntry 
                                 where BranchID = @CompanyId and LedgerName='Revenue'
                                 and (ToID = @ShopId);";

            using (var db = GetConnection())
            {
                var parentId = await db.QueryFirstAsync<long>(parentQuery, new { ShopId = shopId });

                using (var multi = await db.QueryMultipleAsync(fullquery, new
                {
                    CompanyId = parentId,
                    ShopId = shopId
                }))
                {
                    var paid = multi.ReadFirstOrDefault<decimal>();
                    var outstanding = multi.ReadFirstOrDefault<decimal>();
                    return new OutStandingAndIncomeModel
                    {
                        OutStanding = outstanding,
                        Income = paid
                    };
                }
            }



        }

        public async Task<IEnumerable<NotPaidWorkOrderModel>> GetShopOutstandingList(int shopId)
        {

            if (shopId < 1)
                throw new ArgumentNullException("Shop id is null or empty");

            string parentQuery = @"SELECT ParentBranchId from ShopMaster
                                   where Id = (SELECT ShopId from BranchMaster where Id = @ShopId)";

            string query = @"SELECT Manufacture + ' - '+ModelName+' - ' + WorkCode as Manufacture, 
                             WorkCode,ShopName,MaxServiceCost,PaymentStatus,BranchID,PartialPayment,ID,IMEI,
                             ModelName ,
                             (SELECT REPLACE (REPLACE(REPLACE(WorkDescription, '""', ''), '[', ''), ']', '')) as WorkDescription,
                             WorkStatus, CreatedOn, DeliveryDate, ContactPerson + ' : ' + ContactNo AS ContactPerson,
                             StatusColour,UpdatedOn as LastChangedDate FROM dbo.WorkOrderTable 
                             WHERE  dbo.WorkOrderTable.IsActive=1 AND 
                             dbo.WorkOrderTable.BranchID=@ShopId AND 
                             dbo.WorkOrderTable.ForCompany=@CompanyId AND 
                             dbo.WorkOrderTable.WorkStatus='Shop Received' AND 
                             dbo.WorkOrderTable.PaymentStatus !='Paid'";


            using (var db = GetConnection())
            {
                var parentID = await db.QueryFirstAsync<long>(parentQuery, new { ShopId = shopId });
                var outstandingWorkOrders = await db.QueryAsync<NotPaidWorkOrderModel>(query, new
                {
                    ShopId = shopId,
                    CompanyId = parentID
                });

                return outstandingWorkOrders;
            }
        }
        #endregion

    }

}
