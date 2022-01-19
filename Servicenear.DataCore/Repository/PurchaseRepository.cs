using Dapper;
using Ecommerse.Data.Infrastructure;
using Ecommerse.DataCore.IRepository;
using Ecommerse.Model.Models;

using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerse.DataCore.Repository
{
    public class PurchaseRepository : ConnectionBase, IPurchaseRepository
    {
        private static TimeZoneInfo Indian_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        public PurchaseRepository(string connection) :
           base(connection)
        {

        }

        public PurchaseRepository(IDbConnection Connection) : base(Connection)
        {

        }

        #region Purchase 

        public async Task<IEnumerable<PurchaseHeaderModel>> GetPurchases(BranchIDParam parm)
        {
            try
            {

                string query = @"SELECT p.ID as PurchaseID,p.PurchaseDate,p.BillNo,p.BillAmount,p.BranchID,COUNT(pd.ID) AS ItemCount FROM `purchase_header` p LEFT JOIN `purchase_details` pd ON p.ID = pd.`PurchaseID` WHERE  p.`IsActive`=1 AND p.`BranchID`=" + parm.BranchID + " group BY p.`ID`";
                using (var Connection = GetConnection())
                {
                    var result = await Connection.QueryAsync<PurchaseHeaderModel>(query);
                    return result;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public async Task<PurchaseModel> GetPurchaseDetailsByID(PurchaseIDParam parm)
        {
            try
            {
                PurchaseModel result = new PurchaseModel();
                string sql = @"select `ID` as PurchaseID,`PurchaseDate`,`BillNo`,`BillAmount`,`BranchID`,`SellerID`,`ItemCount` from `purchase_header` where `purchase_header`.`ID`=" + parm.PurchaseID + ";select pu.`ID` as PurchaseDetailsID,pu.`ProductID`,pu.`Stock`,pu.`Price`,pu.`PurchaseValue`,p.Name as ProductName FROM `purchase_details` pu,`product` p WHERE pu.`ProductID`=p.`ID` AND pu.`PurchaseID` = " + parm.PurchaseID + ";";
                using (var Connection = GetConnection())
                {
                    using (var multi = Connection.QueryMultipleAsync(sql).Result)
                    {
                        result.Header = multi.ReadFirstOrDefault<PurchaseHeaderModel>();
                        result.Details = multi.ReadAsync<PurchaseDetailsModel>().Result.AsList();

                    }
                }

                return result;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public async Task<string> SavePurchaseDetails(PurchaseParam parm)
        {
            try
            {

                PurchaseHeaderParam headerParm = parm.header;
                DynamicParameters headerParam = new DynamicParameters();
                headerParam.Add("PurchaseDate", (headerParm.PurchaseDate));
                headerParam.Add("BillNo", headerParm.BillNo);
                headerParam.Add("BillAmount", headerParm.BillAmount);


                headerParam.Add("CreatedBy", headerParm.CreatedBy);
                DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Indian_ZONE);
                headerParam.Add("CreatedOn", indianTime);
                headerParam.Add("BranchID", headerParm.BranchID);
                headerParam.Add("SellerID", headerParm.SellerID);
                headerParam.Add("ItemCount", parm.details.Count);
                using (var Connection = GetConnection())
                {
                    int Result = await Connection.ExecuteScalarAsync<int>("SavePurchaseHeader", headerParam, null, null, CommandType.StoredProcedure);

                    if (Result > 0)
                    {
                        //  List<PurchaseDetailsParam> details = new List<PurchaseDetailsParam>();
                        foreach (PurchaseDetailsParam detailsP in parm.details)
                        {
                            DynamicParameters detailsParam = new DynamicParameters();
                            detailsParam.Add("PurchaseID", (Result));
                            //param.Add("BillNo", parm.BillNo);
                            //param.Add("BillAmount", parm.BillAmount);
                            detailsParam.Add("ProductID", detailsP.ProductID);
                            detailsParam.Add("Stock", detailsP.Stock);
                            detailsParam.Add("Price", detailsP.Price);
                            detailsParam.Add("TotalPrice", detailsP.Price * detailsP.Stock);
                            detailsParam.Add("PurchaseValue", detailsP.PurchaseValue);
                            detailsParam.Add("CreatedBy", headerParm.CreatedBy);

                            detailsParam.Add("CreatedOn", indianTime);
                            detailsParam.Add("BranchID", headerParm.BranchID);

                            {
                                await Connection.ExecuteScalarAsync<string>("SavePurchaseDetails", detailsParam, null, null, CommandType.StoredProcedure);

                            }
                        }
                        return GeneralDTO.SuccessMessage;
                    }
                    else
                    {
                        return GeneralDTO.FailedMessage;
                    }

                }
            }
            catch (Exception ex)
            {

                return ex.Message;
            }


        }


        public async Task<string> UpdatePurchaseDetails(PurchaseUpdateParam parm)
        {
            try
            {

                PurchaseHeaderUpdateParam headerParm = parm.header;
                DynamicParameters headerParam = new DynamicParameters();
                headerParam.Add("purchaseID", parm.header.PurchaseID);
                headerParam.Add("PurchaseDate", (headerParm.PurchaseDate));
                headerParam.Add("BillNo", headerParm.BillNo);
                headerParam.Add("BillAmount", headerParm.BillAmount);

                headerParam.Add("UpdatedBy", headerParm.CreatedBy);
                DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Indian_ZONE);
                headerParam.Add("UpdatedOn", indianTime);
                headerParam.Add("BranchID", headerParm.BranchID);
                headerParam.Add("SellerID", headerParm.SellerID);
                headerParam.Add("ItemCount", parm.details.Count);
                using (var Connection = GetConnection())
                {
                    string Result = await Connection.ExecuteScalarAsync<string>("UpdatePurchaseHeader", headerParam, null, null, CommandType.StoredProcedure);

                    if (Result == GeneralDTO.SuccessMessage)
                    {
                        //   List<PurchaseDetailsUpdate> details = new List<PurchaseDetailsUpdate>();
                        foreach (PurchaseDetailsUpdate detailsP in parm.details)
                        {
                            DynamicParameters detailsParam = new DynamicParameters();

                            //param.Add("BillNo", parm.BillNo);
                            //param.Add("BillAmount", parm.BillAmount);

                            detailsParam.Add("ProductID", detailsP.ProductID);
                            detailsParam.Add("Stock", detailsP.Stock);
                            detailsParam.Add("Price", detailsP.Price);
                            detailsParam.Add("TotalPrice", detailsP.Price * detailsP.Stock);
                            detailsParam.Add("PurchaseValue", detailsP.PurchaseValue);

                            if (detailsP.Type == "edited")
                            {
                                detailsParam.Add("PurchaseDetailID", detailsP.PurchaseDetailID);
                                detailsParam.Add("UpdatedBy", headerParm.CreatedBy);

                                detailsParam.Add("UpdatedOn", indianTime);

                                await Connection.ExecuteScalarAsync<string>("UpdatePurchaseDetails", detailsParam, null, null, CommandType.StoredProcedure);
                            }
                            else if (detailsP.Type == "deleted")
                            {
                                DynamicParameters deleteParam = new DynamicParameters();

                                deleteParam.Add("PurchaseDetailID", detailsP.PurchaseDetailID);
                                deleteParam.Add("UpdatedBy", headerParm.CreatedBy);

                                deleteParam.Add("UpdatedOn", indianTime);
                                deleteParam.Add("ProductID", detailsP.ProductID);
                                await Connection.ExecuteScalarAsync<string>("DeletePurchaseDetails", deleteParam, null, null, CommandType.StoredProcedure);
                            }
                            else
                            {
                                detailsParam.Add("PurchaseID", headerParm.PurchaseID);
                                detailsParam.Add("CreatedBy", headerParm.CreatedBy);

                                detailsParam.Add("CreatedOn", indianTime);
                                detailsParam.Add("BranchID", headerParm.BranchID);
                                await Connection.ExecuteScalarAsync<string>("SavePurchaseDetails", detailsParam, null, null, CommandType.StoredProcedure);
                            }
                        }
                        return GeneralDTO.SuccessMessage;
                    }
                    else
                    {
                        return GeneralDTO.FailedMessage;
                    }

                }
            }
            catch (Exception ex)
            {

                return GeneralDTO.FailedMessage;
            }


        }

        //public async Task<string> UpdatePurchaseDetails(PurchaseDetailsUpdate parm)
        //{
        //    DynamicParameters param = new DynamicParameters();
        //    param.Add("purchaseDetailID", (parm.PurchaseDetailID));
        //    param.Add("PurchaseDate", (parm.PurchaseDate));
        //    param.Add("BillNo", parm.BillNo);
        //    param.Add("BillAmount", parm.BillAmount);
        //    param.Add("ProductID", parm.ProductID);
        //    param.Add("Stock", parm.Stock);
        //    param.Add("Price", parm.Price);
        //    param.Add("PurchaseValue", parm.PurchaseValue);

        //    DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Indian_ZONE);

        //    param.Add("UpdatedBy", parm.UpdatedBy);
        //    param.Add("UpdatedOn", indianTime);



        //    //using (var db = GetConnection())
        //    {
        //        string Result = await Connection.ExecuteScalarAsync<string>("UpdatePurchaseDetails", param, null, null, CommandType.StoredProcedure);
        //        return Result;
        //    }
        //}

        public async Task<string> UpdateProductStock(UpdateStockParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("ProductID", (parm.ProductID));
            param.Add("Stock", (parm.Stock));

            DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Indian_ZONE);

            param.Add("UpdatedBy", parm.UpdatedBy);
            param.Add("UpdatedOn", indianTime);



            using (var Connection = GetConnection())
            {
                string Result = await Connection.ExecuteScalarAsync<string>("UpdateProductStock", param, null, null, CommandType.StoredProcedure);
                return Result;
            }
        }
        #endregion
    }
}
