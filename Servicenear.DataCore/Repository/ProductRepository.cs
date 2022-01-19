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
    public class ProductRepository : ConnectionBase, IProductRepository
    {
        //private static TimeZoneInfo Indian_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        private static TimeZoneInfo Indian_ZONE = System.TimeZoneInfo.FindSystemTimeZoneById("Asia/Kolkata");
        public ProductRepository(string connection) :
           base(connection)
        {

        }

        public ProductRepository(IDbConnection Connection) : base(Connection)
        {

        }

        //#region Products
        //public async Task<string> AddCategory(CategoryInsertParam parm)
        //{
        //    DynamicParameters param = new DynamicParameters();

        //    param.Add("ParentCategoryID", parm.ParentCategoryID);
        //    param.Add("ParentCategoryName", parm.ParentCategoryName);
        //    param.Add("Name", parm.Name);
        //    param.Add("Description", parm.Description);
        //    param.Add("CreatedBy", parm.CreatedBy);
        //    DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Indian_ZONE);
        //    param.Add("CreatedOn", indianTime);
        //    param.Add("SellerID", parm.SellerID);
        //    param.Add("Icon", parm.Icon);
        //    using (var Connection = GetConnection())
        //    {
        //        string Result = await Connection.ExecuteScalarAsync<string>("AddCategory", param, null, null, CommandType.StoredProcedure);

        //        return Result;
        //    }
        //}

        //public async Task<string> UpdateCategory(CategoryUpdateParam parm)
        //{
        //    DynamicParameters param = new DynamicParameters();
        //    param.Add("ID", parm.ID);
        //    param.Add("ParentCategoryID", parm.ParentCategoryID);
        //    param.Add("ParentCategoryName", parm.ParentCategoryName);
        //    param.Add("Name", parm.Name);
        //    param.Add("Description", parm.Description);
        //    param.Add("UpdatedBy", parm.UpdatedBy);
        //    DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Indian_ZONE);
        //    param.Add("UpdatedOn", indianTime);
        //    param.Add("SellerID", parm.SellerID);
        //    param.Add("Icon", parm.Icon);
        //    using (var Connection = GetConnection())
        //    {
        //        string Result = await Connection.ExecuteScalarAsync<string>("UpdateCategory", param, null, null, CommandType.StoredProcedure);

        //        return Result;
        //    }
        //}


        //public async Task<string> UpdatePriceByItems(List<ProductPriceUpdateParam> PriceParams)
        //{
        //    string Query = @"UPDATE product";
        //    string HistoryQuery = @"";
        //    string UnitPricequery = " Set UnitPrice=(Case ID ";
        //    string MRPquery = " ,MRP=(Case ID ";
        //    string UpdatedByQuery = " ,UpdatedBy=(Case ID ";
        //    string UpdatedOnQuery = " ,UpdatedOn=(Case ID ";
        //    string IDQuery = " WHERE ID IN (";
        //    DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Indian_ZONE);
        //    int i = 1;
        //    foreach (ProductPriceUpdateParam parm in PriceParams)
        //    {
        //        if (parm.Selected)
        //        {
        //            if (i == PriceParams.Count)
        //            {
        //                UnitPricequery += " WHEN " + parm.ProductID + " THEN " + parm.Price + " END)";
        //                MRPquery += " WHEN " + parm.ProductID + " THEN " + parm.MRP + " END)";
        //                UpdatedByQuery += " WHEN " + parm.ProductID + " THEN " + parm.UpdatedBy + " END)";
        //                UpdatedOnQuery += " WHEN " + parm.ProductID + " THEN '" + indianTime.ToString("yyyy/MM/dd") + "' END)";
        //                IDQuery += "," + parm.ProductID + ")";
        //            }
        //            else
        //            {
        //                UnitPricequery += " WHEN " + parm.ProductID + " THEN " + parm.Price;
        //                MRPquery += " WHEN " + parm.ProductID + " THEN " + parm.MRP;
        //                UpdatedByQuery += " WHEN " + parm.ProductID + " THEN " + parm.UpdatedBy;
        //                UpdatedOnQuery += " WHEN " + parm.ProductID + " THEN '" + indianTime.ToString("yyyy/MM/dd") + "'";
        //                if (i == 1)
        //                {
        //                    IDQuery += parm.ProductID;
        //                }
        //                else
        //                {
        //                    IDQuery += "," + parm.ProductID;
        //                }
        //            }
        //            HistoryQuery += "insert into product_price_update_history(`ProductID`,`UnitPrice`,`MRP`,`Discount`,`CreatedBy`,`CreatedOn`,`IsActive`,`SellerID`)" +
        //                "Values (" + parm.ProductID + "," + parm.Price + "," + parm.MRP + "," + parm.Discount + "," + parm.UpdatedBy + ",'" + indianTime.ToString("yyyy/MM/dd") + "',1," + parm.SellerID + ");";
        //        }

        //        i++;
        //    }
        //    Query += UnitPricequery + MRPquery + UpdatedByQuery + UpdatedOnQuery + IDQuery + ";" + HistoryQuery;
        //    int UpdationResult;
        //    try
        //    {

        //        using (var Connection = GetConnection())
        //        {
        //            using (var multi = Connection.QueryMultipleAsync(Query).Result)
        //            {
        //                UpdationResult = multi.ReadFirstOrDefault<int>();
        //            }
        //        }
        //        return GeneralDTO.SuccessMessage;
        //    }
        //    catch (Exception)
        //    {

        //        return GeneralDTO.FailedMessage;
        //    }



        //}
        //public async Task<IEnumerable<ProductModel>> GetAllProducts(SellerIDParam parm)
        //{

        //    string query = @"SELECT p.`ID`,p.`OutOfStock`,p.`TotalOrdered`,p.`Disabled`,p.`Name` AS ProductName,p.`UnitPrice`,p.`MRP`,p.`Discount`
        //                    ,p.`Description`,p.`Image`,p.`CustomDetails`,p.`CategoryID`,p.`OrganisationID`,p.`SellerID`,p.`UnitName`,
        //                    c.`Name` AS CategoryName,p.`ItemVariants`,p.`VariantGroup`
        //                     FROM `product` p,`category` c WHERE p.`IsActive`=1 and p.`Disabled`=0 and p.`categoryID`=c.`ID`";
        //    if (parm.OrganisationID != 0)
        //    {
        //        query += " AND p.`SellerID` in (SELECT `SellerID` FROM `organisation_seller_relation` WHERE `OrganisationID`=" + parm.OrganisationID + ")";
        //    }
        //    else
        //    {
        //        query += " AND p.`SellerID`=" + parm.SellerID;
        //    }

        //    query += " order by p.`CreatedOn` Desc";
        //    query += " OFFSET " + parm.Skip + "ROWS";
        //    query += " FETCH NEXT " + parm.Take + " ROWS ONLY;";

        //    using (var Connection = GetConnection())
        //    {
        //        var result = await Connection.QueryAsync<ProductModel>(query);
        //        return result;
        //    }
        //}
    
        //public async Task<string> DeleteCategory(DeleteParam parm)
        //{
        //    DynamicParameters param = new DynamicParameters();
        //    param.Add("ID", parm.ID);
        //    DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Indian_ZONE);
        //    param.Add("UpdatedBy", parm.UpdatedBy);
        //    param.Add("UpdatedOn", indianTime);

        //    using (var Connection = GetConnection())
        //    {
        //        string Result = await Connection.ExecuteScalarAsync<string>("DeleteCategory", param, null, null, CommandType.StoredProcedure);
        //        return Result;
        //    }
        //}

        //#endregion
    }
}
