using Dapper;
using Servicenear.Data.Infrastructure;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.DataCore.Repository
{
    public class MbillRepository : ConnectionBase, IMbillRepository
    {
        //  private static TimeZoneInfo Indian_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        //private static TimeZoneInfo Indian_ZONE = System.TimeZoneInfo.FindSystemTimeZoneById("Asia/Kolkata");
        public MbillRepository(string connection) :
          base(connection)
        {

        }

        public MbillRepository(IDbConnection Connection) : base(Connection)
        {

        }
        public async Task<BillTypeModel> CheckCustomerPasscode(PasscodeParms parms)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@CustomerMobile", parms.CustomerMobile, DbType.String, ParameterDirection.Input, -1);
            param.Add("@Passcode", parms.Passcode, DbType.String, ParameterDirection.Input, -1);
            using (var Connection = GetConnection())
            {
                BillTypeModel billType = await Connection.QueryFirstOrDefaultAsync<BillTypeModel>("CheckCustomerPasscode", param, null, null, CommandType.StoredProcedure);
                return billType;
            }
        }

        public async Task<MBillBranchModel> GetShopNameByPasscode(string Passcode)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@Passcode", Passcode, DbType.String, ParameterDirection.Input, -1);
            using (var Connection = GetConnection())
            {
                MBillBranchModel billType = await Connection.QueryFirstOrDefaultAsync<MBillBranchModel>("GetShopNameByPasscode", param, null, null, CommandType.StoredProcedure);
                return billType;
            }
        }

        public async Task<IEnumerable<BillDetailModel>> GetBillDetails(string BillID)
        {
            string QueryString = @"SELECT        dbo.ProductMaster.ItemName, dbo.BillDetails.Qty, dbo.BillDetails.Price, dbo.BillDetails.Discount, dbo.ProductUnit.MRP,CONVERT(varchar, CAST(dbo.BillDetails.RowTotal AS money), 1)  as Total, dbo.BillDetails.Tax AS VatAmt, dbo.BillHeader.ID, 
                         dbo.ProductMaster.Tax AS VatP
FROM            dbo.BillHeader RIGHT OUTER JOIN
                         dbo.BillDetails ON dbo.BillHeader.ID = dbo.BillDetails.BillHead LEFT OUTER JOIN
                         dbo.ProductMaster RIGHT OUTER JOIN
                         dbo.ProductUnit ON dbo.ProductMaster.ID = dbo.ProductUnit.Product ON dbo.BillDetails.Product = dbo.ProductUnit.ID
WHERE (dbo.BillHeader.ID = @BillID) and (dbo.BillDetails.IsActive='True')";
            //
            var dbArgs = new DynamicParameters();

            dbArgs.Add("@BillID", BillID);
            using (var Connection = GetConnection())
            {
                var Billdetails = await Connection.QueryAsync<BillDetailModel>(QueryString, dbArgs);
                return Billdetails;
            }
        }
        public async Task<BillHeaderModel> GetBillHeader(string BillID)
        {
            string QueryString = @"SELECT        dbo.BranchMaster.BranchName as ShopName, dbo.BranchMaster.BranchAddress as Address, dbo.BranchMaster.ContactNo AS PhoneNumber, dbo.BranchMaster.Place, dbo.BranchMaster.District, dbo.BranchMaster.TinNo, 
                         dbo.BranchMaster.RegName, dbo.BranchMaster.CustomerCare,dbo.BranchMaster.WhatsAppNumber, dbo.BranchMaster.Email, dbo.BranchMaster.Extras, dbo.Ledger.Name as CustomerName, dbo.BillHeader.BillNo, dbo.BillHeader.BillDate, dbo.BillHeader.Total, 
                         dbo.BillHeader.GrandTotal, dbo.BillHeader.Discount1 AS Discount, dbo.BillHeader.TransactionType AS InvoiceType, dbo.BillHeader.Returned AS ReturnedAmt, dbo.BillHeader.ID
FROM            dbo.ShopMaster RIGHT OUTER JOIN
                         dbo.BranchMaster ON dbo.ShopMaster.ID = dbo.BranchMaster.ShopID RIGHT OUTER JOIN
                         dbo.BillHeader ON dbo.BranchMaster.ID = dbo.BillHeader.BranchID LEFT OUTER JOIN
                         dbo.Ledger ON dbo.BillHeader.Customer = dbo.Ledger.ID
WHERE (dbo.BillHeader.ID = @BillID)";
            var dbArgs = new DynamicParameters();

            dbArgs.Add("@BillID", BillID);
            using (var Connection = GetConnection())
            {
                var BillHeader = await Connection.QueryFirstAsync<BillHeaderModel>(QueryString, dbArgs);
                return BillHeader;
            }
        }
        public async Task<IEnumerable<WorkDetailsForMbill>> GetWorkOrderByIDForTrack(string WorkID)
        {
            string query = @"SELECT        dbo.WorkOrderTable.AdvanceServiceCost,dbo.WorkOrderTable.MaxServiceCost,dbo.WorkOrderTable.ServiceCost,dbo.WorkOrderTable.Manufacture, dbo.WorkOrderTable.ContactPerson, dbo.WorkOrderTable.DeliveryDate, dbo.WorkOrderTable.ContactNo, dbo.WorkOrderTable.WorkCode, dbo.WorkOrderTable.ID, 
                         dbo.WorkOrderTable.ModelName,dbo.WorkOrderTable.Accessories,
                             (SELECT        REPLACE(REPLACE(REPLACE(dbo.WorkOrderTable.WorkDescription, '""', ''), '[', ''), ']', '') AS Expr1) AS WorkDescription, dbo.WorkOrderTable.WorkStatus,
                             (SELECT        REPLACE(REPLACE(REPLACE(dbo.WorkOrderTrack.ServiceDescription, '""', ''), '[', ''), ']', '') AS Expr1) AS ServiceDescription, dbo.WorkOrderTrack.CustomerDescription, dbo.WorkOrderTrack.CustomerStatus AS TrackStatus, 
                         dbo.WorkOrderTrack.CreatedOn AS TrackDate, dbo.BranchMaster.BranchName, dbo.BranchMaster.BranchAddress, dbo.BranchMaster.Place as BranchPlace
FROM            dbo.WorkOrderTable INNER JOIN
                         dbo.WorkOrderTrack ON dbo.WorkOrderTable.ID = dbo.WorkOrderTrack.WorkID LEFT OUTER JOIN
                         dbo.BranchMaster ON dbo.WorkOrderTable.BranchID = dbo.BranchMaster.ID
WHERE        (dbo.WorkOrderTable.ID = " + WorkID + ")";
            using (var Connection = GetConnection())
            {
                IEnumerable<WorkDetailsForMbill> result = await Connection.QueryAsync<WorkDetailsForMbill>(query);
                return result;
            }
        }



    }
}
