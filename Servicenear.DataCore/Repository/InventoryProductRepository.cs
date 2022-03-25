using Business.Shared.Security;
using Business.Shared.Serialization;
using Dapper;
using Framework.Shared;
using Servicenear.Data.Infrastructure;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.DataCore.Repository
{
    public class InventoryProductRepository : ConnectionBase, IInventoryProductRepository
    {

        #region Ctor
        public InventoryProductRepository(string connectionstring) : base(connectionstring)
        {

        }
        public InventoryProductRepository(IDbConnection Connection) : base(Connection)
        {

        }
        #endregion


        public async Task<IEnumerable<CategoryModel>> GetCategories(SellerIDParam parm)
        {
            try
            {
                string query = @"select `ID`,`Name` as CategoryName,`Icon` from `category` Where `SellerID`=" + parm.SellerID;
                using (var db = GetConnection())
                {
                    var result = await db.QueryAsync<CategoryModel>(query);
                    return result;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<ProductModel>> GetProducts(ProductSearchParam parm)
        {

            string query = @"SELECT p.`ID`,p.`Name` AS ProductName,p.`UnitPrice`,p.`MRP`,p.`Discount`,p.`Description`,p.`Image`,p.`CustomDetails`,p.`CategoryID`,p.`Stock`,p.`MinAlertNo`,p.`Manufacture`,p.`SellerID`,p.`UnitName`,c.`Name` AS CategoryName,p.`SubCategoryID`,p.`Disabled`,p.`OutOfStock`
                             FROM `product` p,`category` c WHERE p.`IsActive`=1 and p.`CategoryID`=c.ID and p.`Name` LIKE '%" + parm.Keyword + "%'";
            if (parm.CategoryID != 0)
            {
                query += " and p.`CategoryID`=" + parm.CategoryID;
            }
            if (parm.SellerID != 0)
            {
                query += " and p.`SellerID`=" + parm.SellerID;
            }
            if (parm.TakeAll)
            {
                query += " order by p.`Name` ";
            }
            else
            {
                parm.FixUp();

                query += " order by p.`Name` LIMIT " + parm.Take + " OFFSET " + parm.Skip;
            }
            query += "";
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<ProductModel>(query);
                return result;
            }
        }

        public async Task<IEnumerable<ProductModel>> GetNewProducts(SellerIDParam parm)
        {

            string query = @"SELECT p.`ID`,p.`Name` AS ProductName,p.`UnitPrice`,p.`MRP`,p.`Discount`,p.`Description`,p.`Image`,p.`CustomDetails`,p.`CategoryID`,p.`Stock`,p.`MinAlertNo`,p.`Manufacture`,p.`SellerID`,p.`UnitName`,c.`Name` AS CategoryName,p.`SubCategoryID`,p.`Disabled`,p.`OutOfStock`
                             FROM `product` p,`category` c WHERE p.`IsActive`=1 and p.`categoryID`=c.`ID` AND p.`SellerID`=" + parm.SellerID;
            if (parm.TakeAll)
            {
                query += " order by p.`CreatedOn` Desc";
            }
            else
            {
                parm.FixUp();

                query += " order by p.`CreatedOn` Desc LIMIT " + parm.Take + " OFFSET " + parm.Skip;
            }
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<ProductModel>(query);
                return result;
            }
        }
        public async Task<IEnumerable<ProductModel>> GetTrendingProducts(SellerIDParam parm)
        {

            string query = @"SELECT p.`ID`,p.`Name` AS ProductName,p.`UnitPrice`,p.`MRP`,p.`Discount`,p.`Description`,p.`Image`,p.`CustomDetails`,p.`CategoryID`,p.`OrganisationID`,p.`Stock`,p.`MinAlertNo`,p.`Manufacture`,p.`SellerID`,p.`UnitName`,c.`Name` AS CategoryName,p.`SubCategoryID`,p.`Disabled`,p.`OutOfStock`
                             FROM `product` p,`category` c WHERE p.`IsActive`=1 and p.`categoryID`=c.`ID` AND p.`SellerID`=" + parm.SellerID;
            if (parm.TakeAll)
            {
                query += " order by p.`TotalOrdered` Desc";
            }
            else
            {
                parm.FixUp();

                query += " order by p.`TotalOrdered` Desc LIMIT " + parm.Take + " OFFSET " + parm.Skip;
            }
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<ProductModel>(query);
                return result;
            }
        }
        public async Task<IEnumerable<ProductModel>> GetFeaturedProducts(SellerIDParam parm)
        {

            string query = @"SELECT p.`ID`, p.`Name` AS ProductName, p.`UnitPrice`, p.`MRP`, p.`Discount`, p.`Description`, p.`Image`, p.`CustomDetails`, p.`CategoryID`, p.`OrganisationID`, p.`SellerID`,p.`Stock`,p.`MinAlertNo`,p.`Manufacture`, p.`UnitName`, c.`Name` AS CategoryName,p.`SubCategoryID`,p.`Disabled`,p.`OutOfStock`
                             FROM `product` p,`category` c,`featured_Products` f WHERE p.`IsActive`=1 AND f.`ProductID`=p.`ID` AND p.`CategoryID`=c.`ID` AND p.`SellerID`=" + parm.SellerID;

            if (parm.TakeAll)
            {
                query += " order by p.`CreatedOn` Desc";
            }
            else
            {
                parm.FixUp();

                query += " order by p.`CreatedOn` Desc LIMIT " + parm.Take + " OFFSET " + parm.Skip;
            }
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<ProductModel>(query);
                return result;
            }
        }


        public async Task<IEnumerable<ProductModel>> GetProductDetails(DeleteProductParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("ID", parm.ID);
            string query = @"SELECT p.`ID`,p.`Name` AS ProductName,p.`UnitPrice`,p.`MRP`,p.`Discount`,p.`Description`,p.`Image`,p.`CustomDetails`,p.`CategoryID`,p.`SellerID`,p.`Stock`,p.`MinAlertNo`,p.`Manufacture`,p.`UnitName`,c.`Name` AS CategoryName
                             FROM `product` p,`category` c WHERE p.`IsActive`=1 and p.`CategoryID`=c.ID and  p.`ID`=" + parm.ID;

            using (var db = GetConnection())
            {
                var Result = await db.QueryAsync<ProductModel>(query);
                return Result;
            }


        }

        public async Task<IEnumerable<ProductModel>> GetSellerWiseProducts(ProductParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("SellerID", parm.SellerID);
            string query = @"select p.*,CONCAT(s.`FirstName`,' ',s.`LastName`) AS SellerName,c.`Name` AS CategoryName
FROM `product` p,`seller` s,`category` c WHERE p.`IsActive`=1 and p.`CategoryID`=c.ID and p.SellerID=s.ID AND p.`SellerID`=" + parm.SellerID;

            using (var db = GetConnection())
            {
                var Result = await db.QueryAsync<ProductModel>(query);
                return Result;
            }
        }




        public async Task<string> AddCategory(CategoryParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            int ParentCategoryID = 0;
            int.TryParse(parm.ParentCategoryID, out ParentCategoryID);
            param.Add("Name", (parm.Name));
            param.Add("Description", parm.Description);
            param.Add("CreatedBy", parm.CreatedBy);

            param.Add("CreatedOn", DateTime.Now);
            param.Add("Icon", parm.Icon);
            param.Add("ParentCategoryID", ParentCategoryID);
            param.Add("SellerID", parm.SellerID);
            using (var db = GetConnection())
            {
                string Result = await db.ExecuteScalarAsync<string>("AddCategory", param, null, null, CommandType.StoredProcedure);

                return Result;
            }
        }
        public async Task<int> UpdateCategory(UpdateCategoryParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("ID", parm.ID);
            param.Add("Name", (parm.Name));
            param.Add("Description", parm.Description);
            param.Add("CreatedBy", parm.CreatedBy);

            param.Add("CreatedOn", DateTime.Now);
            param.Add("Icon", parm.Icon);
            param.Add("ParentCategoryID", parm.ParentCategoryID);
            using (var db = GetConnection())
            {
                int Result = await db.ExecuteScalarAsync<int>("UpdateCategory", param, null, null, CommandType.StoredProcedure);

                return Result;
            }
        }
        public async Task<string> AddProduct(ProductParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("Name", (parm.Name));
            param.Add("UnitPrice", parm.UnitPrice);
            param.Add("MRP", parm.MRP);
            param.Add("Discount", parm.Discount);
            param.Add("Description", parm.Description);
            param.Add("Image", parm.Image);
            param.Add("CustomDetails", parm.CustomDetails);
            param.Add("CreatedBy", parm.CreatedBy);

            param.Add("CreatedOn", DateTime.Now);

            param.Add("CategoryID", parm.CategoryID);

            param.Add("SellerID", parm.SellerID);
            param.Add("BranchID", parm.BranchID);
            param.Add("Stock", parm.Stock);
            param.Add("MinAlertNo", parm.MinAlertNo);
            param.Add("Manufacture", parm.Manufacture);
            param.Add("UnitName", parm.UnitName);


            using (var db = GetConnection())
            {
                string Result = await db.ExecuteScalarAsync<string>("AddProduct", param, null, null, CommandType.StoredProcedure);
                return Result;
            }
        }

        public async Task<string> AddMultipleProduct(List<ProductParam> parms)
        {
            try
            {
                foreach (ProductParam parm in parms)
                {
                    DynamicParameters param = new DynamicParameters();
                    param.Add("Name", (parm.Name));
                    param.Add("UnitPrice", parm.UnitPrice);
                    param.Add("MRP", parm.MRP);
                    param.Add("Discount", parm.Discount);
                    param.Add("Description", parm.Description);
                    param.Add("Image", parm.Image);
                    param.Add("CustomDetails", parm.CustomDetails);
                    param.Add("CreatedBy", parm.CreatedBy);

                    param.Add("CreatedOn", DateTime.Now);

                    param.Add("CategoryID", parm.CategoryID);

                    param.Add("SellerID", parm.SellerID);
                    param.Add("BranchID", parm.BranchID);
                    param.Add("Stock", parm.Stock);
                    param.Add("MinAlertNo", parm.MinAlertNo);
                    param.Add("Manufacture", parm.Manufacture);
                    param.Add("UnitName", parm.UnitName);


                    using (var db = GetConnection())
                    {
                        string Result = await db.ExecuteScalarAsync<string>("AddProduct", param, null, null, CommandType.StoredProcedure);
                        return Result;
                    }
                }
            }
            catch (Exception ex)
            {

                return GeneralDTO.FailedMessage;
            }
            return GeneralDTO.SuccessMessage;
        }

        //public async Task<int> InsertProductFromExcel(ProductNameParm parm)
        //{
        //    DynamicParameters param = new DynamicParameters();
        //    param.Add("Name", (parm.Name));
        //    param.Add("CategoryName", parm.CategoryName);


        //   using (var db = GetConnection())
        //    {
        //        int Result = await db.ExecuteScalarAsync<int>("InsertProductFromExcel", param, null, null, CommandType.StoredProcedure);
        //        return Result;
        //    }
        //}
        public async Task<string> UpdateProduct(UpdateProductParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("ID", parm.ID);
            param.Add("Name", parm.Name);
            param.Add("UnitPrice", parm.UnitPrice);
            param.Add("MRP", parm.MRP);
            param.Add("Discount", parm.Discount);
            param.Add("Description", parm.Description);
            param.Add("Image", parm.Image);
            param.Add("CustomDetails", parm.CustomDetails);


            param.Add("UpdatedBy", parm.UpdatedBy);
            param.Add("UpdatedOn", DateTime.Now);
            param.Add("CategoryID", parm.CategoryID);
            param.Add("SellerID", parm.SellerID);

            param.Add("MinAlertNo", parm.MinAlertNo);
            param.Add("Manufacture", parm.Manufacture);
            param.Add("UnitName", parm.UnitName);
            using (var db = GetConnection())
            {
                string Result = await db.ExecuteScalarAsync<string>("UpdateProduct", param, null, null, CommandType.StoredProcedure);
                return Result;
            }
        }

        public async Task<string> DeleteProduct(DeleteProductParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("ID", parm.ID);

            param.Add("UpdatedBy", parm.UpdatedBy);
            param.Add("UpdatedOn", DateTime.Now);

            using (var db = GetConnection())
            {
                string Result = await db.ExecuteScalarAsync<string>("DeleteProduct", param, null, null, CommandType.StoredProcedure);
                return Result;
            }
        }


        public async Task<string> UpdateProductImage(int ProductID, string ImageName)
        {
            try
            {



                DynamicParameters param = new DynamicParameters();
                param.Add("ID", ProductID);
                param.Add("ImageName", ImageName);

                using (var db = GetConnection())
                {
                    int Result = await db.ExecuteScalarAsync<int>("UpdateProductImage", param, null, null, CommandType.StoredProcedure);

                    return GeneralDTO.SuccessMessage;
                }

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<InventoryDashbordModel> GetInventoryDashbord(SellerIDParam parm)
        {
            try
            {
                InventoryDashbordModel result = new InventoryDashbordModel();
                if (parm.SellerID == 0)
                {
                    return result;
                }
                else
                {
                    DateTime ThisMonthFirstDate = Convert.ToDateTime(DateTime.UtcNow.Year.ToString() + "-" + DateTime.UtcNow.Month.ToString() + "-" + "1");
                    DateTime ThisYearFirstDate = (Convert.ToDateTime(DateTime.UtcNow.Year + "-1-1"));


                    string sql = @"SELECT Count(`ID`) as ProductCount,Sum(`Stock`) as ProductStock,Sum(`UnitPrice`*`Stock`) as ProductStockValue FROM `product` WHERE `SellerID`=" + parm.SellerID + " And `IsActive`=1;SELECT Count(ID) as PurchaseCount,Sum(`BillAmount`) as TotalPurchaseAmount FROM `purchase_header` where `SellerID`=" + parm.SellerID + " And `IsActive`=1;SELECT Count(`ID`) as VenderCount FROM `vendor` Where `SellerID`=" + parm.SellerID + " AND `IsActive`=1;SELECT Count(`ID`) as CategoriesCount FROM `category` Where `SellerID`=" + parm.SellerID + " AND `IsActive`=1;" +
                        "SELECT Count(ID) as PurchaseCount,Sum(`BillAmount`) as TotalPurchaseAmount FROM `purchase_header` WHERE `SellerID`=" + parm.SellerID + " And `IsActive`=1 AND `PurchaseDate` BETWEEN '" + ThisMonthFirstDate + "' and '" + DateTime.UtcNow.ToString("yyyy-MM-dd") + "';SELECT Count(ID) as PurchaseCount,Sum(`BillAmount`) as TotalPurchaseAmount FROM `purchase_header` WHERE `SellerID`=" + parm.SellerID + " And `IsActive`=1 AND `PurchaseDate` BETWEEN '" + ThisYearFirstDate + "' and '" + DateTime.Now.ToString("yyyy-MM-dd") + "';" +
                        "SELECT count(ID)  FROM `order_header` WHERE `DirectOrder`=1 AND `SellerID`=" + parm.SellerID + " And `IsActive`=1 AND `CreatedOn` BETWEEN '" + ThisMonthFirstDate + "' and '" + DateTime.UtcNow.ToString("yyyy-MM-dd") + "';SELECT count(ID)  FROM `order_header` WHERE `DirectOrder`= 0 AND `SellerID`= " + parm.SellerID + " And `IsActive`= 1 AND `CreatedOn` BETWEEN '" + ThisMonthFirstDate + "' and '" + DateTime.UtcNow.ToString("yyyy-MM-dd") + "';";

                    using (var multi = GetConnection().QueryMultipleAsync(sql).Result)
                    {
                        result.ProductCount = multi.ReadFirstOrDefault<ProductCountModel>();
                        result.PurchaseCount = multi.ReadFirstOrDefault<PurchaseCountModel>();
                        result.VenderCount = multi.ReadFirstOrDefault<int>();
                        result.CategoriesCount = multi.ReadFirstOrDefault<int>();
                        result.ThisMonthPurchaseCount = multi.ReadFirstOrDefault<PurchaseCountModel>();
                        result.ThisYearPurchaseCount = multi.ReadFirstOrDefault<PurchaseCountModel>();
                        result.ExternalSalesCount = multi.ReadFirstOrDefault<int>();
                        result.JobWiseSalesCunt = multi.ReadFirstOrDefault<int>();
                    }

                    return result;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
