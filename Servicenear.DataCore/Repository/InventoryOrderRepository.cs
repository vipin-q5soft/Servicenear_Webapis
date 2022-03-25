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
    public class InventoryOrderRepository : ConnectionBase, IInventoryOrderRepository
    {

        #region Ctor
        public InventoryOrderRepository(string connectionstring) : base(connectionstring)
        {


        }
        public InventoryOrderRepository(IDbConnection Connection) : base(Connection)
        {

        }
        #endregion


        #region Order
        public async Task<string> GetBillNumber()
        {

            string query = @"SELECT BillNo FROM `order_header` order by id desc LIMIT 1";
            //SELECT * FROM `cart` c ,`cart_detail` cd WHERE c.`ID`= cd.`CartID` AND c.`IsActive`=1 AND c.`ID`=1
            using (var db = GetConnection())
            {
                var result = await db.QueryFirstOrDefaultAsync<string>(query);
                if (result != "" && result != null)
                {
                    int LastBillNumber = 0;
                    int.TryParse(result, out LastBillNumber);
                    return (LastBillNumber + 1).ToString();
                }
                else
                {
                    return "1";
                }

            }
        }
        public async Task<IEnumerable<OrderModel>> GetAllOrdersByUser(UserIDParam parm)
        {

            string query = @"SELECT * FROM `order_header` WHERE `IsActive`=1 AND `UserID`=" + parm.UserID;
            //SELECT * FROM `cart` c ,`cart_detail` cd WHERE c.`ID`= cd.`CartID` AND c.`IsActive`=1 AND c.`ID`=1
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<OrderModel>(query);
                return result;
            }
        }
        public async Task<string> CreateOrderFromAdmin(AnonymousOrderDetails parm)
        {
            DynamicParameters param = new DynamicParameters();
            /// param.Add("OrderID", parm.OrderID);


            param.Add("TotalAmount", parm.TotalAmount);
            param.Add("CustomerName", parm.CustomerName);
            param.Add("DeliveryAddress", parm.CustomerAddress);
            param.Add("CustomerPhone", parm.PhoneNumber);

            param.Add("CreatedBy", parm.CreatedBy);
            param.Add("CreatedOn", DateTime.Now);


            //SELECT * FROM `cart` c ,`cart_detail` cd WHERE c.`ID`= cd.`CartID` AND c.`IsActive`=1 AND c.`ID`=1
            using (var db = GetConnection())
            {
                string result = await db.ExecuteScalarAsync<string>("CreateOrderFromAdmin", param, null, null, CommandType.StoredProcedure);
                return result;
            }
        }
        public async Task<IEnumerable<OrderModel>> GetAllOrdersByDateWise(OrderSearchParam parm)
        {

            string query = @"SELECT * FROM `order_header` WHERE `IsActive`=1 AND `CreatedOn` BETWEEN '" + parm.FromDate.ToString("yyyy-MM-dd") + "' and '" + parm.ToDate.AddDays(1).ToString("yyyy-MM-dd") + "'";
            //SELECT * FROM `cart` c ,`cart_detail` cd WHERE c.`ID`= cd.`CartID` AND c.`IsActive`=1 AND c.`ID`=1
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<OrderModel>(query);
                return result;
            }
        }
        public async Task<IEnumerable<OrderModel>> GetAllOrdersByStatus(OrderByStatusParam parm)
        {

            string query = @"SELECT * FROM `order_header` WHERE `order_header`.`IsActive`=1 AND `order_header`.`OrderStatus` = '" + parm.Status + "'";

            if (parm.TakeAll)
            {
                query += " order by `order_header`.`CreatedOn` Desc";
            }
            else
            {
                parm.FixUp();

                query += " order by `order_header`.`CreatedOn` Desc LIMIT " + parm.Take + " OFFSET " + parm.Skip;
            }
            //SELECT * FROM `cart` c ,`cart_detail` cd WHERE c.`ID`= cd.`CartID` AND c.`IsActive`=1 AND c.`ID`=1
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<OrderModel>(query);
                return result;
            }
        }
        public async Task<IEnumerable<OrderModel>> GetNonDeliveredOrders(Paging parm)
        {

            string query = @"SELECT * FROM `order_header` WHERE `order_header`.`IsActive`=1 AND `order_header`.`OrderStatus` != 'Delivered'";

            if (parm.TakeAll)
            {
                query += " order by `order_header`.`CreatedOn` Desc";
            }
            else
            {
                parm.FixUp();

                query += " order by `order_header`.`CreatedOn` Desc LIMIT " + parm.Take + " OFFSET " + parm.Skip;
            }
            //SELECT * FROM `cart` c ,`cart_detail` cd WHERE c.`ID`= cd.`CartID` AND c.`IsActive`=1 AND c.`ID`=1
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<OrderModel>(query);
                return result;
            }
        }
        public async Task<IEnumerable<DeliveryAddressModel>> GetDeliveryAddressByUser(UserIDParam parm)
        {
            if (parm.UserID <= 0)
                return null;
            string query = @"SELECT `ID`,`Address`,`ContactName`,`ContactNo`,`Place`,`Pin` as PinCode,`Landmark` FROM `user_address` WHERE `UserID`=" + parm.UserID + " AND `IsActive`=1";
            //SELECT * FROM `cart` c ,`cart_detail` cd WHERE c.`ID`= cd.`CartID` AND c.`IsActive`=1 AND c.`ID`=1
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<DeliveryAddressModel>(query);
                return result;
            }
        }

        public async Task<IEnumerable<DeliveryAddressModel>> GetDeliveryAddressByID(UserAddressIDParam parm)
        {
            if (parm.ID <= 0)
                return null;
            string query = @"SELECT `Address`,`ContactName`,`ContactNo`,`Place`,`Pin` as PinCode,`Landmark` FROM `user_address` WHERE `user_address`.`ID`=" + parm.ID + " AND `IsActive`=1";
            //SELECT * FROM `cart` c ,`cart_detail` cd WHERE c.`ID`= cd.`CartID` AND c.`IsActive`=1 AND c.`ID`=1
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<DeliveryAddressModel>(query);
                return result;
            }
        }
        public async Task<OrderEditModel> GetOrderDetails(DetailParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("ID", parm.ID);
            string Headerquery = @"SELECT `ID` AS OrderID , `UserID`, `BillNo`, `TotalAmount`, `ExpDeliveryDate`, `DeliveryType`, `CustomerName`, `DeliveryAddress`, `DeliveryPlace`, `DeliveryLandMark`, `DeliveryPincode`,`OrderStatus`,`CreatedOn` FROM  `order_header` WHERE `IsActive`=1 AND `ID`=" + parm.ID;
            string Detailquery = @"SELECT od.`ID` AS orderdetailID, od.`ProductID`,p.`Image`,p.`Name` AS Productname, od.`Quantity`, od.`Price`, od.`TotalPrice` FROM `order_detail` od,`product` p WHERE od.`IsActive`=1 AND od.`ProductID` = p.ID AND od.`OrderID`=" + parm.ID;
            OrderEditModel Result = new OrderEditModel();
            using (var db = GetConnection())
            {
                var HeaderResult = await db.QueryFirstOrDefaultAsync<OrderHeaderModel>(Headerquery);
                Result.header = HeaderResult;
            }
            using (var db = GetConnection())
            {
                var DetailResult = await db.QueryAsync<OrderDetailModel>(Detailquery);
                Result.details = DetailResult.ToList();
            }
            return Result;
        }

        public async Task<IEnumerable<OrderDetails>> GetUserCart(UserIDParam parm)
        {

            string query = @"SELECT o.*,p.`Name` as ProductName,p.`Image` FROM `order_detail` o,`product` p  Where o.ProductID=p.ID AND o.`UserID`=" + parm.UserID + " AND o.`CartFlag` = 1 AND o.`ISACTIVE`=1 ";
            //SELECT * FROM `cart` c ,`cart_detail` cd WHERE c.`ID`= cd.`CartID` AND c.`IsActive`=1 AND c.`ID`=1
            using (var db = GetConnection())
            {
                if (parm.DirectBuyNo > 0)
                {
                    query += "AND o.`DirectBuyNo`=" + parm.DirectBuyNo;
                }
                {
                    var result = await db.QueryAsync<OrderDetails>(query);
                    return result;
                }
            }
        }

        public async Task<IEnumerable<OrderDetails>> GetJobBasedProducts(JobIDModel parm)
        {
            string query = "";
            if (parm.IsUsedDevice)
            {
                query = @"SELECT o.*,CONCAT(u.`Manufacture`,' ',u.`ModelName`) as ProductName,u.`DevicePhoto` as Image FROM `order_detail` o,`used_devices` u  Where o.ProductID=u.ID AND o.`JobNumber`='" + parm.JobNumber + "'  AND o.`ISACTIVE`=1 and o.`CartFlag`=1  AND o.`SellerID`=" + parm.SellerID;
            }
            else
            {
                query = @"SELECT o.*,p.`Name` as ProductName,p.`Image` FROM `order_detail` o,`product` p  Where o.ProductID=p.ID AND o.`JobNumber`='" + parm.JobNumber + "'  AND o.`ISACTIVE`=1 and o.`CartFlag`=1 AND o.`SellerID`=" + parm.SellerID;
            }
            //SELECT * FROM `cart` c ,`cart_detail` cd WHERE c.`ID`= cd.`CartID` AND c.`IsActive`=1 AND c.`ID`=1
            using (var db = GetConnection())

            {
                var result = await db.QueryAsync<OrderDetails>(query);
                return result;
            }
        }

        public async Task<IEnumerable<UsedProductsListModel>> GetUsedProductsList(BranchParms parm)
        {

            string query = @"SELECT `OrderID`, `JobID`, `JobNumber`, `Username`, COUNT(`ProductID`) AS TotalNoOfProduct, SUM(`TotalPrice`) TotalPrice , `CreatedOn` FROM `order_detail` WHERE `order_detail`.`IsActive`=1";

            if (parm.IsDateChecked)
            {
                query += " AND  `order_detail`.`CreatedOn` BETWEEN '" + parm.FromDate.ToString("yyyy-MM-dd") + "' and '" + parm.ToDate.AddDays(1).ToString("yyyy-MM-dd") + "'";
            }
            query += " GROUP BY `JobID`";
            //SELECT * FROM `cart` c ,`cart_detail` cd WHERE c.`ID`= cd.`CartID` AND c.`IsActive`=1 AND c.`ID`=1
            using (var db = GetConnection())

            {
                var result = await db.QueryAsync<UsedProductsListModel>(query);
                return result;
            }
        }

        public async Task<ProductsUsedCountModel> GetJobWiseProductsUsedCount(JobIDModel parm)
        {

            string query = @" SELECT COUNT(`ID`) as TotalPartsUsed,SUM(`TotalPrice`) as TotalPrice FROM `order_detail` WHERE `JobNumber`='" + parm.JobNumber + "' AND `ISACTIVE`=1 ";
            //SELECT * FROM `cart` c ,`cart_detail` cd WHERE c.`ID`= cd.`CartID` AND c.`IsActive`=1 AND c.`ID`=1
            using (var db = GetConnection())

            {
                var result = await db.QueryFirstOrDefaultAsync<ProductsUsedCountModel>(query);
                return result;
            }
        }
        public async Task<int> GetUserCartCount(UserIDParam parm)
        {

            string query = @"SELECT COUNT(ID) FROM `order_detail` Where `order_detail`.`UserID`=" + parm.UserID + " AND `order_detail`.`CartFlag` = 1 AND `order_detail`.`ISACTIVE`=1";
            //SELECT * FROM `cart` c ,`cart_detail` cd WHERE c.`ID`= cd.`CartID` AND c.`IsActive`=1 AND c.`ID`=1
            using (var db = GetConnection())
            {
                var result = await db.ExecuteScalarAsync<int>(query);
                return result;
            }
        }

        public async Task<int> GetJobCartCount(JobIDModel parm)
        {

            string query = @"SELECT COUNT(ID) FROM `order_detail` Where `order_detail`.`JobNumber`='" + parm.JobNumber + "' AND `order_detail`.`CartFlag` = 1 AND `order_detail`.`ISACTIVE`=1";
            //SELECT * FROM `cart` c ,`cart_detail` cd WHERE c.`ID`= cd.`CartID` AND c.`IsActive`=1 AND c.`ID`=1
            using (var db = GetConnection())
            {
                var result = await db.ExecuteScalarAsync<int>(query);
                return result;
            }
        }
        public async Task<string> AddCartItemsOnCheckout(List<CartParam> CartParms)
        {
            try
            {
                using (var db = GetConnection())
                {
                    string query = "select(DirectBuyNo) from `order_detail` WHERE `order_detail`.`UserID`= " + CartParms.FirstOrDefault().UserID + " ORDER BY DirectBuyNo Desc LIMIT 1";
                    {
                        int result = await db.ExecuteScalarAsync<int>(query);
                        int DirectBuyNo = result + 1;
                        if (result > 0)
                        {
                            foreach (CartParam parm in CartParms)
                            {

                                DynamicParameters param = new DynamicParameters();
                                param.Add("BranchID", parm.BranchID);
                                param.Add("JobId", parm.JobId);
                                param.Add("UserID", parm.UserID);
                                param.Add("ProductID", parm.ProductID);
                                param.Add("Quantity", parm.Quantity);
                                param.Add("Price", parm.Price);


                                param.Add("CreatedBy", parm.CreatedBy);
                                param.Add("CreatedOn", DateTime.Now);
                                param.Add("UpdatedBy", parm.CreatedBy);
                                param.Add("UpdatedOn", DateTime.Now);
                                param.Add("DirectBuyNo", DirectBuyNo);
                                //using (var db = GetConnection())
                                //{
                                await GetConnection().ExecuteAsync("AddCart", param, null, null, CommandType.StoredProcedure);
                                //}
                            }
                        }

                        return DirectBuyNo.ToString();
                    }
                }


            }
            catch (Exception)
            {

                return GeneralDTO.FailedMessage;
            }
        }
        public async Task<string> InventoryAddCart(CartParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("BranchID", parm.BranchID);
            param.Add("JobId", parm.JobId);
            param.Add("UserID", parm.UserID);
            param.Add("ProductID", parm.ProductID);
            param.Add("Quantity", parm.Quantity);
            param.Add("Price", parm.Price);


            param.Add("CreatedBy", parm.CreatedBy);
            param.Add("CreatedOn", DateTime.Now);
            param.Add("UpdatedBy", parm.CreatedBy);
            param.Add("UpdatedOn", DateTime.Now);
            param.Add("DirectBuyNo", 0);
            param.Add("JobNumber", parm.JobNumber);
            param.Add("Username", parm.Username);
            param.Add("DirectOrder", parm.DirectOrder);
            param.Add("IsUsedDevice", parm.IsUsedDevice);
            param.Add("SellerID", parm.SellerID);
            using (var db = GetConnection())
            {
                string Result = await db.ExecuteScalarAsync<string>("InventoryAddCart", param, null, null, CommandType.StoredProcedure);
                return Result;
            }
        }

        public async Task<string> AddUsedDeviceCart(CartParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("BranchID", parm.BranchID);
            param.Add("JobId", parm.JobId);
            param.Add("UserID", parm.UserID);
            param.Add("ProductID", parm.ProductID);
            param.Add("Quantity", parm.Quantity);
            param.Add("Price", parm.Price);


            param.Add("CreatedBy", parm.CreatedBy);
            param.Add("CreatedOn", DateTime.Now);
            param.Add("UpdatedBy", parm.CreatedBy);
            param.Add("UpdatedOn", DateTime.Now);
            param.Add("DirectBuyNo", 0);
            param.Add("JobNumber", parm.JobNumber);
            param.Add("Username", parm.Username);
            param.Add("DirectOrder", parm.DirectOrder);
            param.Add("IsUsedDevice", parm.IsUsedDevice);
            param.Add("SellerID", parm.SellerID);
            using (var db = GetConnection())
            {
                string Result = await db.ExecuteScalarAsync<string>("AddUsedDeviceCart", param, null, null, CommandType.StoredProcedure);
                return Result;
            }
        }

        public async Task<string> UpdateUsedDeviceCart(UpdateCartParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("ID", parm.ID);
            param.Add("ProductID", parm.ProductID);
            param.Add("Quantity", parm.Quantity);
            param.Add("PreviousQuantity", parm.PreviousQuantity);
            param.Add("Price", parm.Price);
            // param.Add("CartFlag", parm.CartFlag);

            param.Add("UpdatedBy", parm.UpdatedBy);
            param.Add("UpdatedOn", DateTime.Now);

            using (var db = GetConnection())
            {
                string Result = await db.ExecuteScalarAsync<string>("UpdateCart", param, null, null, CommandType.StoredProcedure);
                return Result;
            }
        }

        public async Task<string> InventoryUpdateCart(UpdateCartParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("ID", parm.ID);
            param.Add("ProductID", parm.ProductID);
            param.Add("Quantity", parm.Quantity);
            param.Add("PreviousQuantity", parm.PreviousQuantity);
            param.Add("Price", parm.Price);
            // param.Add("CartFlag", parm.CartFlag);

            param.Add("UpdatedBy", parm.UpdatedBy);
            param.Add("UpdatedOn", DateTime.Now);
            param.Add("SellerID", parm.SellerID);
            using (var db = GetConnection())
            {
                string Result = await db.ExecuteScalarAsync<string>("InventoryUpdateCart", param, null, null, CommandType.StoredProcedure);
                return Result;
            }
        }

        public async Task<string> AddOrder(OrderParam parm)
        {
            string newBillNumber = await GetBillNumber();
            DynamicParameters param = new DynamicParameters();
            param.Add("UserID", parm.UserID);
            param.Add("BillNo", newBillNumber);
            param.Add("TotalAmount", parm.TotalAmount);
            param.Add("ExpDeliveryDate", parm.ExpDeliveryDate);
            param.Add("DeliveryType", parm.DeliveryType);
            param.Add("DeliveryAddress", parm.DeliveryAddress);
            param.Add("DeliveryLandMark", parm.DeliveryLandMark);
            param.Add("CustomerName", parm.CustomerName);
            param.Add("CustomerPhone", parm.CustomerPhone);
            param.Add("DeliveryPlace", parm.DeliveryPlace);
            param.Add("DeliveryPincode", parm.DeliveryPincode);
            param.Add("OrderStatus", parm.OrderStatus);

            param.Add("CreatedBy", parm.CreatedBy);
            param.Add("CreatedOn", DateTime.Now);
            param.Add("UpdatedBy", parm.CreatedBy);
            param.Add("UpdatedOn", DateTime.Now);
            param.Add("DirectBuyNo", parm.DirectBuyNo);
            param.Add("JobNumber", parm.JobNumber);
            param.Add("DirectOrder", parm.DirectOrder);
            param.Add("IsUsedDevice", parm.IsUsedDevice);
            //param.Add("SellerID", parm.SellerID);
            using (var db = GetConnection())
            {
                string Result = await db.ExecuteScalarAsync<string>("InventoryAddOrder", param, null, null, CommandType.StoredProcedure);
                return Result;
            }
        }
        public async Task<string> CreateUserAddress(DeliveryAddressParam parm)
        {
            string newBillNumber = await GetBillNumber();
            DynamicParameters param = new DynamicParameters();
            param.Add("UserID", parm.UserID);

            param.Add("DeliveryAddress", parm.DeliveryAddress);
            param.Add("DeliveryLandMark", parm.DeliveryLandMark);
            param.Add("CustomerName", parm.CustomerName);
            param.Add("CustomerPhone", parm.CustomerPhone);
            param.Add("DeliveryPlace", parm.DeliveryPlace);
            param.Add("DeliveryPincode", parm.DeliveryPincode);


            param.Add("CreatedBy", parm.CreatedBy);
            param.Add("CreatedOn", DateTime.Now);


            using (var db = GetConnection())
            {
                string Result = await db.ExecuteScalarAsync<string>("CreateUserAddress", param, null, null, CommandType.StoredProcedure);
                return Result;
            }
        }

        public async Task<string> UpdateUserAddress(DeliveryAddressUpdateParam parm)
        {
            string newBillNumber = await GetBillNumber();
            DynamicParameters param = new DynamicParameters();
            param.Add("ID", parm.ID);
            param.Add("UserID", parm.UserID);

            param.Add("DeliveryAddress", parm.DeliveryAddress);
            param.Add("DeliveryLandMark", parm.DeliveryLandMark);
            param.Add("CustomerName", parm.CustomerName);
            param.Add("CustomerPhone", parm.CustomerPhone);
            param.Add("DeliveryPlace", parm.DeliveryPlace);
            param.Add("DeliveryPincode", parm.DeliveryPincode);


            param.Add("UpdatedBy", parm.UpdatedBy);
            param.Add("UpdatedOn", DateTime.Now);


            using (var db = GetConnection())
            {
                string Result = await db.ExecuteScalarAsync<string>("UpdateUserAddress", param, null, null, CommandType.StoredProcedure);
                return Result;
            }
        }
        public async Task<string> InventoryDeleteCart(DeleteParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("ID", parm.ID);

            param.Add("UpdatedBy", parm.UpdatedBy);
            param.Add("UpdatedOn", DateTime.Now);
            param.Add("ProductID", parm.ProductID);
            using (var db = GetConnection())
            {
                string Result = await db.ExecuteScalarAsync<string>("DeleteCart", param, null, null, CommandType.StoredProcedure);
                return Result;
            }
        }

        public async Task<string> DeleteUsedDviceCart(DeleteParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("ID", parm.ID);

            param.Add("UpdatedBy", parm.UpdatedBy);
            param.Add("UpdatedOn", DateTime.Now);
            param.Add("ProductID", parm.ProductID);
            using (var db = GetConnection())
            {
                string Result = await db.ExecuteScalarAsync<string>("DeleteUsedDviceCart", param, null, null, CommandType.StoredProcedure);
                return Result;
            }
        }

        public async Task<string> UpdateOrderStatus(ChangeOrderStatus parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("ID", parm.ID);
            param.Add("OrderStatus", parm.OrderStatus);

            param.Add("UpdatedBy", parm.UpdatedBy);
            param.Add("UpdatedOn", DateTime.Now);

            using (var db = GetConnection())
            {
                string Result = await db.ExecuteScalarAsync<string>("UpdateOrderStatus", param, null, null, CommandType.StoredProcedure);
                return Result;
            }
        }
        public async Task<string> UpdateOrderTotalAmount(UpdateTotalAmount parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("ID", parm.OrderID);
            param.Add("TotalAmount", parm.TotalAmount);

            param.Add("UpdatedBy", parm.UpdatedBy);
            param.Add("UpdatedOn", DateTime.Now);

            using (var db = GetConnection())
            {
                string Result = await db.ExecuteScalarAsync<string>("UpdateOrderTotalAmount", param, null, null, CommandType.StoredProcedure);
                return Result;
            }
        }
        public async Task<IEnumerable<OrderDetails>> GetUsedDeviceCart(JobIDModel parm)
        {

            string query = @"SELECT o.*,u.`Manufacture`+' '+u.`ModelName` as ProductName,u.`DevicePhoto` as Image FROM `order_detail` o,`used_devices` u  Where o.ProductID=u.ID AND o.`JobNumber`='" + parm.JobNumber + "'  AND o.`ISACTIVE`=1 ";
            //SELECT * FROM `cart` c ,`cart_detail` cd WHERE c.`ID`= cd.`CartID` AND c.`IsActive`=1 AND c.`ID`=1
            using (var db = GetConnection())

            {
                var result = await db.QueryAsync<OrderDetails>(query);
                return result;
            }
        }
        public async Task<OrderEditModel> GetOrderDetailsByOrder(OrderHeaderIDModel parm)
        {
            try
            {
                string sql = "";
                OrderEditModel result = new OrderEditModel();
                if (parm.IsUsedDevice)
                {
                    sql = @"SELECT o.OrderID,o.ProductID,CONCAT(u.`Manufacture`,' ',u.`ModelName`) as ProductName,u.`DevicePhoto` as Image,o.Price,o.Quantity,o.TotalPrice,o.CreatedBy FROM `order_detail` o,`used_devices` u  Where o.ProductID=u.ID AND o.`ISACTIVE`=1 And `order_detail`.OrderID=" + parm.OrderID + ";" +
                    "Select ID as OrderID,UserID,BillNo,TotalAmount,ExpDeliveryDate,DeliveryType,CustomerName,DeliveryAddress,DeliveryPlace,DeliveryLandMark,DeliveryPincode,OrderStatus,CreatedOn from order_header where ID=" + parm.OrderID + ";";
                }
                else
                {
                    sql = @"SELECT o.ProductID,p.`Name` as ProductName,p.`Image`,o.Price,o.Quantity,o.TotalPrice,o.CreatedBy FROM `order_detail` o,`product` p  Where o.ProductID=p.ID AND o.`ISACTIVE`=1  And `order_detail`.OrderID=" + parm.OrderID + ";" +
                                        "Select ID as OrderID,UserID,BillNo,TotalAmount,ExpDeliveryDate,DeliveryType,CustomerName,DeliveryAddress,DeliveryPlace,DeliveryLandMark,DeliveryPincode,OrderStatus,CreatedOn from order_header where ID=" + parm.OrderID + ";";
                }


                using (var multi = GetConnection().QueryMultipleAsync(sql).Result)
                {
                    result.details = multi.Read<OrderDetailModel>();
                    result.header = multi.ReadFirstOrDefault<OrderHeaderModel>();
                }

                return result;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<int> GetUserIDByUsername(UserExcistParam parm)
        {
            string query = @"SELECT Count(*) FROM `login` WHERE `UserName`=" + parm.UserName + " AND `IsActive`=1";
            //SELECT * FROM `cart` c ,`cart_detail` cd WHERE c.`ID`= cd.`CartID` AND c.`IsActive`=1 AND c.`ID`=1
            int result = 0;
            using (var db = GetConnection())
            {
                result = await db.QueryFirstOrDefaultAsync<int>(query);
            }
            if (result > 0)
            {
                using (var db = GetConnection())
                {
                    string UserIDquery = @"SELECT `UserID` FROM `login` WHERE `UserName`=" + parm.UserName + " AND `IsActive`=1";
                    return await db.QueryFirstOrDefaultAsync<int>(UserIDquery);
                }
            }
            else
            {
                UserParam Userparm = new UserParam();
                Userparm.FirstName = "";
                Userparm.LastName = "";
                Userparm.Username = parm.UserName;
                Userparm.MobileNo = parm.UserName;
                Userparm.Password = "";
                string NewUserID = await AddUser(Userparm);
                if (NewUserID == GeneralDTO.SuccessMessage)
                {
                    using (var db = GetConnection())
                    {
                        string UserIDquery = @"SELECT `UserID` FROM `login` WHERE `UserName`=" + parm.UserName + " AND `IsActive`=1";
                        return await db.QueryFirstOrDefaultAsync<int>(UserIDquery);
                    }
                }
            }
            return result;




          
        }

        public async Task<string> AddUser(UserParam parm)
        {
            DynamicParameters param = new DynamicParameters();
     
            param.Add("SSDToken", null);
            param.Add("OrganisationID", null);
            param.Add("Email", null);
            param.Add("FirstName", parm.FirstName);
            param.Add("LastName", parm.LastName);
            param.Add("MobileNo", parm.MobileNo);
            param.Add("Username", parm.Username);
            param.Add("Password", parm.Password);
            /*param.Add("District", parm.District);
            param.Add("State", parm.State);
            param.Add("Country", parm.Country);
            param.Add("Pin", parm.Pin);
            param.Add("Landmark", parm.Landmark);
            param.Add("ShippingBilling", parm.ShippingBilling);*/

            param.Add("CreatedOn", DateTime.Now);
            param.Add("UpdatedOn", DateTime.Now);

            using (var db = GetConnection())
            {
                string Result = await db.ExecuteScalarAsync<string>("AddUser", param, null, null, CommandType.StoredProcedure);
                return Result;
            }
        }
        #endregion

    }
}
