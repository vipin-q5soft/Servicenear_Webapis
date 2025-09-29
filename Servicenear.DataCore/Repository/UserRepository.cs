using Dapper;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Servicenear.Data.Infrastructure;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Servicenear.DataCore.Repository
{
    public class UserRepository : ConnectionBase, IUserRepository
    {
        public UserRepository(IConfiguration configuration) : base(configuration)
        {

        }
        public UserRepository(string connection) :
            base(connection)
        {

        }
        //public UserRepository(IDbConnection Connection) : base(Connection)
        //{

        //}
        public async Task<ResponseObj> ResetPassword(ResetPassword resetRequest)
        {
            resetRequest.Validate();

            using (var Connection = GetConnection())
            {
                string query = @"UPDATE StaffMaster SET Password=@Password where Username =@Username";
                var result = await Connection.ExecuteAsync(query, new
                {
                    Username = resetRequest.PhoneNumber,
                    Password = resetRequest.Password
                });

                if (result > 0)
                    return new ResponseObj { Result = GeneralDTO.SuccessMessage };

                return new ResponseObj { Result = GeneralDTO.FailedMessage };
            }
        }

        public async Task<ResponseObj> ResetAdminUserPassword(ResetAdminUserParam resetRequest)
        {


            using (var Connection = GetConnection())
            {
                string query = @"UPDATE StaffMaster SET Password='123456' where ID =" + resetRequest.UserId + " and BranchId=" + resetRequest.BranchId;
                var result = await Connection.ExecuteAsync(query);

                if (result > 0)
                    return new ResponseObj { Result = GeneralDTO.SuccessMessage };

                return new ResponseObj { Result = GeneralDTO.FailedMessage };
            }
        }




        public async Task<ServicenearUsageBillModel> GetBillDetailsByBranch(BranchParms parm)
        {

            using (var Connection = GetConnection())
            {
                string query = @"Select ID as BranchId,BranchName,PendingBillAmount  from BranchMaster where ID=@Id";
                var result = await Connection.QueryFirstOrDefaultAsync<ServicenearUsageBillModel>(query, new
                {
                    Id = parm.BranchID,

                });

                return result;
            }
        }

        public async Task<string> InsertIncomingApiLog(string callBackUrl, string requestData, string responseData, string apiType, string methodName)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@CallBackUrl", callBackUrl, DbType.String, ParameterDirection.Input, -1);
            param.Add("@RequestData", requestData, DbType.String, ParameterDirection.Input, -1);
            param.Add("@ResponseData", responseData, DbType.String, ParameterDirection.Input, -1);
            param.Add("@ApiType", apiType, DbType.String, ParameterDirection.Input, -1);
            param.Add("@MethodName", methodName, DbType.String, ParameterDirection.Input, -1);

            using (var Connection = GetConnection())
            {
                string Result = await Connection.ExecuteScalarAsync<string>("InsertIncomingApiLog", param, null, null, CommandType.StoredProcedure);
                return Result;
            }

        }

        public async Task<string> InsertSubscriptionPaymentRequest(SubscriptionPaymentRquestParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchId", parm.BranchId, DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@SubscriptionAmount", parm.SubscriptionAmount, DbType.Double, ParameterDirection.Input, -1);
            param.Add("@PaymentReffId", parm.PaymentReffId, DbType.String, ParameterDirection.Input, -1);
            param.Add("@PaymentStatus", parm.PaymentStatus, DbType.String, ParameterDirection.Input, -1);

            using (var Connection = GetConnection())
            {
                string Result = await Connection.ExecuteScalarAsync<string>("InsertSubscriptionPaymentRequest", param, null, null, CommandType.StoredProcedure);
                return Result;
            }

        }

        public async Task<ResponseObj> UpdatePaymentVerifiedStatus(string RazorpayPaymentLinkId, int branchId)
        {


            using (var Connection = GetConnection())
            {
                string query = @"UPDATE ServicenearSubscriptionPaymentRequest SET IsVerified=1,UpdatedOn=DATEDIFF(s, '1970-01-01', GETUTCDATE()) where PaymentReffId =@PaymentReffId and BranchId=@BranchId";
                var result = await Connection.ExecuteAsync(query, new
                {
                    PaymentReffId = RazorpayPaymentLinkId,
                    BranchId = branchId
                });

                if (result > 0)
                    return new ResponseObj { Result = GeneralDTO.SuccessMessage };

                return new ResponseObj { Result = GeneralDTO.FailedMessage };
            }


        }
        public async Task<IEnumerable<PaymentStatusCheckParam>> GetAllPaymentsNotVerifies()
        {

            using (var Connection = GetConnection())
            {
                string query = @"Select ID as BranchId,BranchName,PendingBillAmount  from ServicenearSubscriptionPaymentRequest where IsVerified!=0 And where (dateadd(S, [CreatedOn], '1970-01-01')) > " + DateTime.Now.AddMonths(-3).ToString("yyyy-MM-dd");
                var result = await Connection.QueryAsync<PaymentStatusCheckParam>(query);


                return result;
            }
        }
        public async Task<ThirdPartyBranchDetailsModel> GetThirdPartyIdForPayment(int branchId)
        {
            using (var Connection = GetConnection())
            {
                string query = @"Select PaymentThirdPartyId,BranchName,ContactNo,IsShop from BranchMaster where Id=" + branchId;
                return await Connection.QueryFirstOrDefaultAsync<ThirdPartyBranchDetailsModel>(query);

            }
        }
        public async Task<int> GetBranchIdBySellerUnique(string sellerUnique)
        {
            using (var Connection = GetConnection())
            {
                string query = @"SELECT TOP 1 id FROM BranchMaster WHERE SalesPOSSettings like  '%" + sellerUnique + "%' order by id desc;";
                return await Connection.QueryFirstOrDefaultAsync<int>(query);

            }
        }
        public async Task<SellerAuthParam> GetSellerAuthDetails(int branchId)
        {
            using (var Connection = GetConnection())
            {
                string query = @"Select SalesPOSSettings from BranchMaster where Id=" + branchId;
                string salesPOSSettings = await Connection.QueryFirstOrDefaultAsync<string>(query);


                SellerAuthParam sellerAuthParam = JsonConvert.DeserializeObject<SellerAuthParam>(salesPOSSettings);
                return sellerAuthParam;
            }
        }
        public async Task<string> getSalesPosIdByUserId(int userId)
        {
            using (var Connection = GetConnection())
            {
                string query = @"Select SalesPOSUserId from StaffMaster where StaffMaster.Id=" + userId;
                string SalesPOSUserId = await Connection.QueryFirstOrDefaultAsync<string>(query);
                return SalesPOSUserId;
            }
        }
        public async Task<string> getStaffNameById(int userId)
        {
            using (var Connection = GetConnection())
            {
                string query = @"Select concat(Name,' (',Username,')') from StaffMaster where StaffMaster.Id=" + userId;
                string SalesPOSUserId = await Connection.QueryFirstOrDefaultAsync<string>(query);
                return SalesPOSUserId;
            }
        }
    }
} // End of namespace
