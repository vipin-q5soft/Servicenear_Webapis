using Business.Shared.Security;
using Business.Shared.Serialization;
using Dapper;
using Ecommerse.ModelCore.Models;
using Framework.Shared;

using Microsoft.Extensions.Configuration;
using Servicenear.Data.Infrastructure;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Threading.Tasks;

namespace Servicenear.DataCore.Repository
{
    public class StaffRepository : ConnectionBase, IStaffRepository
    {

        #region Ctor
        public StaffRepository(IConfiguration configuration) : base(configuration)
        {

        }
        public StaffRepository(string connectionstring) : base(connectionstring)
        {

        }
        //public StaffRepository(IDbConnection Connection) : base(Connection)
        //{

        //}
        #endregion


        public async Task<BranchIdAndUserIdDataModel> getBranchIdByUserNameAndPassword(string userName, string password)
        {

            string query = @"SELECT StaffMaster.BranchID,StaffMaster.Id as UserId FROM StaffMaster WHERE StaffMaster.Username='" + userName + "' AND StaffMaster.Password='" + password + "'";
            using (var Connection = GetConnection())
            {
                var branchId = await Connection.QueryFirstOrDefaultAsync<BranchIdAndUserIdDataModel>(query);
                return branchId;
            }
        }

        public async Task<CurrentUser> LoginAsync(LoginSearchParams parms, string LastUpdateDate)
        {
            DynamicParameters LoginParms = new DynamicParameters();
            LoginParms.Add("@UserName", parms.UserName, DbType.String, ParameterDirection.Input, -1);
            LoginParms.Add("@Password", parms.Password, DbType.String, ParameterDirection.Input, -1);
            string query = @"SELECT     dbo.StaffMaster.Name as Username, isnull(dbo.StaffMaster.SalesPOSUserId,0) as SalesPOSUserId,dbo.BranchMaster.WhatsappEnabled,dbo.BranchMaster.CoreUser,dbo.StaffMaster.UserType, dbo.StaffMaster.Password,
                       dbo.StaffMaster.IsPin , dbo.StaffMaster.BranchID, dbo.BranchMaster.BranchCode, dbo.StaffMaster.ID AS UserID, dbo.ShopMaster.ShopName,dbo.ShopMaster.ParentBranchID,
                      (select dbo.BranchMaster.EcomSellerID from dbo.BranchMaster where dbo.BranchMaster.ID=dbo.ShopMaster.ParentBranchID) as ParentEcomSellerID, dbo.StaffMaster.IsAdmin, dbo.StaffMaster.IsShop, dbo.StaffMaster.ConfigurationJson,
                      dbo.ShopMaster.Address, dbo.ShopMaster.Id AS ShopId,dbo.BranchMaster.EcomSellerID,dbo.BranchMaster.BranchName,dbo.BranchMaster.Place, dbo.StaffMaster.PrivilegeJson AS UserPermissionsJson, dbo.StaffMaster.StatusPrivilegeJson
                      ,dbo.BranchMaster.CreatedOn as RegisteredDate,dbo.BranchMaster.BranchType,dbo.BranchMaster.FieldsToDisplay,dbo.BranchMaster.AccessoriesToDisplay,
					  JSON_VALUE(dbo.BranchMaster.SalesPOSSettings, '$.IsPosEnabled') as IsPosEnabled
            FROM         dbo.BranchMaster LEFT OUTER JOIN
                      dbo.ShopMaster ON dbo.BranchMaster.ShopID = dbo.ShopMaster.ID AND dbo.BranchMaster.ShopID = dbo.ShopMaster.ID AND dbo.BranchMaster.ShopID = dbo.ShopMaster.ID RIGHT OUTER JOIN
                      dbo.StaffMaster ON dbo.BranchMaster.ID = dbo.StaffMaster.BranchID
            WHERE        (dbo.StaffMaster.IsActive=1) AND (dbo.StaffMaster.Username =@UserName) AND (dbo.StaffMaster.Password = @Password) ";


            using (var Connection = GetConnection())
            {
                LoginModel loginUser = await Connection.QueryFirstOrDefaultAsync<LoginModel>(query, LoginParms);

                if (loginUser == null)
                    throw new DomainException("Username/password is incorrect");
                bool IsnewCustomer = false;
                //  string LastUpdateDate = ConfigurationManager.AppSettings["LastUpdateDate"];
                if (Convert.ToDateTime(LastUpdateDate) < loginUser.RegisteredDate)
                {
                    IsnewCustomer = true;
                }
                else
                {
                    IsnewCustomer = false;
                }
                var currentUser = new CurrentUser
                {
                    UserID = loginUser.UserID,
                    ShopId = loginUser.ShopId,
                    BranchID = loginUser.BranchID,
                    ParentBranchID = loginUser.ParentBranchID,
                    Username = loginUser.Username,
                    UserType = loginUser.UserType,
                    Name = loginUser.Name,
                    BranchCode = loginUser.BranchCode,
                    BranchName = loginUser.BranchName,
                    ShopName = loginUser.ShopName,
                    IsAdmin = loginUser.IsAdmin,
                    IsShop = loginUser.IsShop,
                    Place = loginUser.Place,
                    Address = loginUser.Address,
                    IsPin = loginUser.IsPin,
                    Result = loginUser.Result,
                    EcomSellerID = loginUser.EcomSellerID,
                    ParentEcomSellerID = loginUser.ParentEcomSellerID,
                    NewUser = IsnewCustomer,
                    BranchType = loginUser.BranchType,
                    RegisterdDate = loginUser.RegisteredDate,
                    Configuration = loginUser.ConfigurationJson,
                    Functionalities = JsonSeralization.DeSeralize<Dictionary<UserFunctionality, bool>>(loginUser.UserPermissionsJson),
                    JobStatusPrivileges = JsonSeralization.DeSeralize<Dictionary<StatusFunctionality, bool>>(loginUser.StatusPrivilegeJson),
                    CoreUser = loginUser.CoreUser,
                    WhatsappEnabled = loginUser.WhatsappEnabled,
                    SalesPOSUserId = loginUser.SalesPOSUserId,
                    FieldsToDisplay = loginUser.FieldsToDisplay,
                    AccessoriesToDisplay = loginUser.AccessoriesToDisplay,
                    IsPosEnabled = loginUser.IsPosEnabled


                };
                return currentUser;
            }
        }


        public async Task<CurrentUser> LoginProcessWithKey(LoginSearchParams parms, string LastUpdateDate)
        {
            DynamicParameters LoginParms = new DynamicParameters();
            LoginParms.Add("@UserName", parms.UserName, DbType.String, ParameterDirection.Input, -1);
            LoginParms.Add("@Password", parms.Password, DbType.String, ParameterDirection.Input, -1);
            Guid g = Guid.NewGuid();
            string GuidString = Convert.ToBase64String(g.ToByteArray());
            GuidString = GuidString.Replace("=", "");
            GuidString = GuidString.Replace("+", "");
            // string AuthKey=
            LoginParms.Add("@AuthKey", GuidString, DbType.String, ParameterDirection.Input, -1);


            using (var Connection = GetConnection())
            {
                var result = await Connection.ExecuteScalarAsync("LoginProcess", LoginParms, null, null, CommandType.StoredProcedure);
                if (result.ToString() == GeneralDTO.SuccessMessage)
                {
                    CurrentUser user = await LoginAsync(parms, LastUpdateDate);
                    user.AuthKey = GuidString;
                    return user;
                }
                else
                    return null;
            }
        }

        public async Task<string> SaveGeneratedOTP(OTPParam parm)
        {


            try
            {
                if (string.IsNullOrWhiteSpace(parm.PhoneNumber) || parm == null)
                    throw new ArgumentNullException(nameof(parm.PhoneNumber));
                DynamicParameters param = new DynamicParameters();

                param.Add("@PhoneNumber", parm.PhoneNumber, DbType.String, ParameterDirection.Input, -1);
                param.Add("@OTP", (parm.OTP), DbType.String, ParameterDirection.Input, -1);
                using (var Connection = GetConnection())
                {
                    var result = await Connection.ExecuteScalarAsync("SaveGeneratedOTP", param, null, null, CommandType.StoredProcedure);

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

        public async Task<string> CompareOTP(OTPParam parm)
        {
            if (string.IsNullOrWhiteSpace(parm.PhoneNumber))
                throw new ArgumentNullException(nameof(parm.PhoneNumber));


            string query = @"SELECT  Count(ID) from [GeneratedOTPs] Where [PhoneNumber]='" + parm.PhoneNumber + "' and [OTP]='" + parm.OTP + "' and [IsActive]=1";
            using (var Connection = GetConnection())
            {
                var OTPCount = await Connection.ExecuteScalarAsync<int>(query);
                if (OTPCount > 0)
                {
                    query = @"Update [GeneratedOTPs] set [IsActive]=0 Where [PhoneNumber]='" + parm.PhoneNumber + "' and [OTP]='" + parm.OTP + "'";
                    int UpdateResult = await Connection.ExecuteScalarAsync<int>(query);
                    return GeneralDTO.SuccessMessage;
                }
                else
                {
                    return GeneralDTO.FailedMessage;
                }
            }
        }
        public async Task<int> UserExistsCheck(string PhoneNumber)
        {
            if (string.IsNullOrWhiteSpace(PhoneNumber))
                throw new ArgumentNullException(nameof(PhoneNumber));

            DynamicParameters Parms = new DynamicParameters();
            Parms.Add("@UserName", PhoneNumber);

            string query = @"SELECT  Count(ID) from StaffMaster Where Username=@UserName";
            using (var Connection = GetConnection())
            {
                var loginUser = await Connection.ExecuteScalarAsync(query, Parms);
                return Convert.ToInt32(loginUser);
            }
        }
        public async Task<IEnumerable<StaffModel>> GetStaffAsync(SearchParms parms)
        {
            string query = @"SELECT        dbo.UserTypeMaster.UserType as UserTypeName, dbo.StaffMaster.Name,dbo.StaffMaster.PhoneNumber, dbo.StaffMaster.Password, dbo.BranchMaster.BranchName, dbo.StaffMaster.Username, dbo.StaffMaster.IsActive, dbo.ShopMaster.ShopName,dbo.StaffMaster.ID,dbo.StaffMaster.BranchID, dbo.ShopMaster.ID as ShopID,dbo.UserTypeMaster.ID as UserTypeID
FROM            dbo.StaffMaster INNER JOIN
                         dbo.UserTypeMaster ON dbo.UserTypeMaster.ID = dbo.StaffMaster.UserType INNER JOIN
                         dbo.BranchMaster ON dbo.StaffMaster.BranchID = dbo.BranchMaster.ID INNER JOIN
                         dbo.ShopMaster ON dbo.ShopMaster.ID = dbo.BranchMaster.ShopID
WHERE        (dbo.StaffMaster.IsActive = 1) ";

            string KeywordSearch = "";

            KeywordSearch += parms.BranchName != null ? "AND ((dbo.BranchMaster.BranchName LIKE '%" + parms.BranchName + "%')" : "";

            KeywordSearch += KeywordSearch == "" ? (parms.ShopName != null ? "AND ((dbo.ShopMaster.ShopName LIKE '%" + parms.ShopName + "%') " : "") : parms.ShopName != null ? "OR (dbo.ShopMaster.ShopName LIKE '%" + parms.ShopName + "%') " : "";
            KeywordSearch += KeywordSearch == "" ? (parms.BranchName != null ? "AND ((dbo.BranchMaster.BranchName LIKE '%" + parms.StaffName + "%') " : "") : parms.BranchName != null ? "OR (dbo.BranchMaster.BranchName LIKE '%" + parms.BranchName + "%') " : "";
            KeywordSearch += KeywordSearch == "" ? (parms.StaffName != null ? "AND ((dbo.StaffMaster.Name LIKE '%" + parms.StaffName + "%') " : "") : parms.StaffName != null ? "OR (dbo.StaffMaster.Name LIKE '%" + parms.StaffName + "%') " : "";
            KeywordSearch += KeywordSearch != "" ? ")" : "";
            query += KeywordSearch;
            using (var Connection = GetConnection())
            {
                var ledger = await Connection.QueryAsync<StaffModel>(query);

                return ledger;
            }
        }

        #region User Private methods
        private string InsertQueryGenerator(StaffMaster Staff)
        {
            string Query = @"Insert into StaffMaster ([ID]
           ,[Name]
           ,[Username]
           ,[Password]
           ,[BasicSalary]
           ,[DA]
           ,[TA]
           ,[IsActive]
           ,[BranchID]
           ,[PhoneNumber]
           ,[PrivilegeJson]
           ,[StatusPrivilegeJson]
           ,[Address]
           ,[IsAdmin]
           ,[Designation]) values((SELECT top 1 CONVERT(VARCHAR(10),(SUBSTRING(CONVERT(VARCHAR(10),ID), 1, 1)+CONVERT(VARCHAR(10),CONVERT(INT, SUBSTRING(CONVERT(VARCHAR(10),ID), 2, 20))+1))) FROM StaffMaster order by ID desc),'" + Staff.Name + "','" + Staff.Username + "','" + Staff.Password + "',0,0,0,1," + Staff.BranchID + ",'" + Staff.PhoneNumber + "','" + Staff.Features.ToJson() + "','" + Staff.JobStatusPrivileges.ToJson() + "','" + Staff.Address + "',0,'" + Staff.Designation + "')";
            //"SELECT CAST(SCOPE_IDENTITY() as int);";
            return Query;
        }

        private string UpdateQueryGenerator(StaffMaster Staff)
        {
            string Query = @"Update StaffMaster Set [Name]='" + Staff.Name + "',[Username]= '" + Staff.Username + "',[Password]= '" + Staff.Password + "',[BranchID]=" + Staff.BranchID + " ,[PhoneNumber]= '" + Staff.PhoneNumber + "',[Designation]='" + Staff.Designation + "',[Address]='" + Staff.Address + "',[PrivilegeJson]='" + Staff.Features.ToJson() + "',[StatusPrivilegeJson]='" + Staff.JobStatusPrivileges.ToJson() + "' Where ID=" + Staff.ID;
            return Query;
        }
        #endregion

        public async Task<IEnumerable<string>> InsertStaff(StaffMaster Staff)
        {
            Staff.Validate();

            string Query = "";
            if (Staff.ID == null)
                Query = InsertQueryGenerator(Staff);
            else
                Query = UpdateQueryGenerator(Staff);
            using (var Connection = GetConnection())
            {
                //Todo return inserted id
                var staffResult = await Connection.QueryAsync<string>(Query);

                return staffResult;
            }
        }
        //Create BranchUser
        public async Task<string> CreateBranchUser(StaffMaster StaffMasterModel)
        {

            try
            {
                if (StaffMasterModel == null) return "Failed";
                DynamicParameters param = new DynamicParameters();
                param.Add("@Name", StaffMasterModel.Name, DbType.String, ParameterDirection.Input, -1);
                param.Add("@Designation", (StaffMasterModel.Designation), DbType.String, ParameterDirection.Input, -1);
                param.Add("@Username", StaffMasterModel.Username, DbType.String, ParameterDirection.Input, -1);
                param.Add("@Password", StaffMasterModel.Password, DbType.String, ParameterDirection.Input, -1);
                param.Add("@BranchID", Convert.ToInt32(StaffMasterModel.BranchID), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@PhoneNumber", (StaffMasterModel.PhoneNumber), DbType.String, ParameterDirection.Input, -1);
                param.Add("@Address", (StaffMasterModel.Address), DbType.String, ParameterDirection.Input, -1);
                param.Add("@CreatedBy", Convert.ToInt32(StaffMasterModel.CreatedBy), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@CreatedOn", DateTime.Now, DbType.DateTime, ParameterDirection.Input, -1);
                param.Add("@UpdatedBy", Convert.ToInt32(StaffMasterModel.CreatedBy), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@UpdatedOn", DateTime.Now, DbType.DateTime, ParameterDirection.Input, -1);

                //param.Add("@BillHeaderInsert", HeadetDT);
                //param.Add("@BillDetailsInsert", DetailsDT);

                using (var Connection = GetConnection())
                {
                    var result = await Connection.ExecuteScalarAsync("CreateBranchUser", param, null, null, CommandType.StoredProcedure);
                    //  Console.WriteLine(result);
                    // MessageBox.Show(result);
                    return result.ToString();
                }
                //if (result != null)
                //    return GeneratlDTO.SuccessMessage;
                //else
                //    return GeneratlDTO.FailedMessage;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                //   return ex.Message;
                throw;
            }
        }


        //Update Branch User
        public async Task<string> UpdateBranchUser(StaffMasterUpdateModel StaffMasterModel)
        {

            try
            {
                if (StaffMasterModel == null) return "Failed";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ID", Convert.ToInt32(StaffMasterModel.ID), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@Name", StaffMasterModel.Name, DbType.String, ParameterDirection.Input, -1);
                param.Add("@Desgnation", (StaffMasterModel.Designation), DbType.String, ParameterDirection.Input, -1);
                param.Add("@Username", StaffMasterModel.Username, DbType.String, ParameterDirection.Input, -1);
                param.Add("@Password", StaffMasterModel.Password, DbType.String, ParameterDirection.Input, -1);
                param.Add("@PhoneNumber", (StaffMasterModel.PhoneNumber), DbType.String, ParameterDirection.Input, -1);
                param.Add("@Address", (StaffMasterModel.Address), DbType.String, ParameterDirection.Input, -1);
                param.Add("@UpdatedBy", Convert.ToInt32(StaffMasterModel.UpdatedBy), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@UpdatedOn", Convert.ToDateTime(StaffMasterModel.UpdatedOn), DbType.DateTime, ParameterDirection.Input, -1);


                using (var Connection = GetConnection())
                {
                    var result = await Connection.ExecuteScalarAsync("UpdateBranchUser", param, null, null, CommandType.StoredProcedure);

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

        //Delete User
        public async Task<string> DeleteUserByID(StaffDeleteModel StaffMasterModel)
        {

            try
            {
                if (StaffMasterModel == null) return "Failed";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ID", Convert.ToInt32(StaffMasterModel.ID), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@UpdatedBy", Convert.ToInt32(StaffMasterModel.UpdatedBy), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@UpdatedOn", Convert.ToDateTime(StaffMasterModel.UpdatedOn), DbType.DateTime, ParameterDirection.Input, -1);


                using (var Connection = GetConnection())
                {
                    var result = await Connection.ExecuteScalarAsync("DeleteUserByID", param, null, null, CommandType.StoredProcedure);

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


        //Update Branch User Status
        public async Task<string> UpdateBranchUserStatus(UserStatusUpdateParams UpdateModel)
        {

            try
            {
                if (UpdateModel == null) return "Failed";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ID", Convert.ToInt32(UpdateModel.ID), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@IsActive", Convert.ToBoolean(UpdateModel.ActiveValue), DbType.Boolean, ParameterDirection.Input, -1);
                param.Add("@UpdatedBy", Convert.ToInt32(UpdateModel.CreatedBy), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@UpdatedOn", Convert.ToDateTime(UpdateModel.CreatedOn), DbType.DateTime, ParameterDirection.Input, -1);


                using (var Connection = GetConnection())
                {
                    var result = await Connection.ExecuteScalarAsync("UpdateBranchUserStatus", param, null, null, CommandType.StoredProcedure);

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



        //Update Branch User Status
        public async Task<string> UpdateBranchUserPassword(UserPasswordParams UpdateModel)
        {

            try
            {
                if (UpdateModel == null) return "Failed";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ID", Convert.ToInt32(UpdateModel.ID), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@OldPassword", UpdateModel.OldPassword, DbType.String, ParameterDirection.Input, -1);
                param.Add("@NewPassword", UpdateModel.NewPassword, DbType.String, ParameterDirection.Input, -1);
                param.Add("@UpdatedBy", Convert.ToInt32(UpdateModel.CreatedBy), DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@UpdatedOn", Convert.ToDateTime(UpdateModel.CreatedOn), DbType.DateTime, ParameterDirection.Input, -1);
                using (var Connection = GetConnection())
                {
                    var result = await Connection.ExecuteScalarAsync("UpdateBranchUserPassword", param, null, null, CommandType.StoredProcedure);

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

        //Update Branch User Status
        public async Task<string> ChangeUserPasscode(PasscodeParams UpdateModel)
        {

            try
            {
                if (UpdateModel == null) return "Failed";
                DynamicParameters param = new DynamicParameters();

                param.Add("@ID", Convert.ToInt32(UpdateModel.ID));
                param.Add("@Password", UpdateModel.Password);
                param.Add("@NewPinNumber", UpdateModel.NewPinNumber);
                param.Add("@BranchID", Convert.ToInt32(UpdateModel.BranchID));
                param.Add("@UpdatedBy", Convert.ToInt32(UpdateModel.CreatedBy));

                param.Add("@UpdatedOn", Convert.ToDateTime(UpdateModel.CreatedOn));
                using (var Connection = GetConnection())
                {
                    var result = await Connection.ExecuteScalarAsync("ChangeUserPasscode", param, null, null, CommandType.StoredProcedure);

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

        //Get All UserTypes
        public async Task<IEnumerable<UserTypes>> GetUserTypes(BranchModel branch)
        {
            string Query = @"select ID as UserTypeID,UserType as UserTypename from [dbo].[UserTypeMaster] where  [IsActive]='True' And BranchID=" + branch.BranchID;
            using (var Connection = GetConnection())
            {
                var userTypes = await Connection.QueryAsync<UserTypes>(Query);

                return userTypes;
            }
        }
        public async Task<IEnumerable<UserTypes>> GetUserTypesForUserManagement()
        {
            string Query = @"select ID as UserTypeID,UserType as UserTypename from [dbo].[UserTypeMaster] where  [IsActive]=1";
            using (var Connection = GetConnection())
            {
                var userTypes = await Connection.QueryAsync<UserTypes>(Query);

                return userTypes;
            }
        }
        //Get Master Settings of the logined User
        public async Task<IEnumerable<SettingsModel>> GetMasterSettingsAsync(BranchModel Branch)
        {

            string query = @"SELECT ID,SettingName,SettingValue FROM mastersettings where CompanyID=(select top 1 shopID from branchmaster where ID=" + Branch.BranchID + ")";
            using (var Connection = GetConnection())
            {
                return await Connection.QueryAsync<SettingsModel>(query);
            }

        }
        public async Task<IEnumerable<DefaultPermissionsModel>> GetDefaultSettingsAsync(BranchModel Branch)
        {


            string query = @"SELECT SettingValue as Setting,'false' as Value FROM mastersettings where CompanyID=(select top 1 shopID from branchmaster where ID=" + Branch.BranchID + ")";
            using (var Connection = GetConnection())
            {
                return await Connection.QueryAsync<DefaultPermissionsModel>(query);
            }


        }
        //Get User Settings of the logined User
        public async Task<string> GetUserSettingsForLoginAsync(int UserID)
        {
            //string query = @"select ID,StaffName from usertable ";
            //if (parms == null)
            //    return null;

            string query = @"SELECT SettingsData from UserSettings WHERE UserID =" + UserID;

            using (var Connection = GetConnection())
            {
                return await Connection.QueryFirstOrDefaultAsync<string>(query);
            }


        }
        //Get User Settings of the logined User
        public async Task<StaffSettingsModel> GetUserSettingsAsync(UserParams User)
        {
            //            string query = @"SELECT        dbo.StaffMaster.Name, dbo.UserTypeMaster.UserType, dbo.UserSettings.SettingsData, dbo.StaffMaster.PhoneNumber, dbo.StaffMaster.Username, dbo.UserSettings.UserID, dbo.StaffMaster.PrivilegeJson
            //FROM            dbo.UserSettings RIGHT OUTER JOIN
            //                         dbo.StaffMaster ON dbo.UserSettings.UserID = dbo.StaffMaster.ID LEFT OUTER JOIN
            //                         dbo.UserTypeMaster ON dbo.StaffMaster.UserType = dbo.UserTypeMaster.ID
            //WHERE        (dbo.UserSettings.UserID =" + User.UserID + ")";

            using (var Connection = GetConnection())
            {
                var result = await Connection.QueryFirstAsync<StaffSettingsModel>("select Name,PhoneNumber,UserName,PrivilegeJson from StaffMaster where Id = @Id", new { Id = User.UserID });

                result.Functionalities = JsonSeralization.DeSeralize<Dictionary<UserFunctionality, bool>>(result.PrivilegeJson);
                result.JobStatusPrivileges = JsonSeralization.DeSeralize<Dictionary<StatusFunctionality, bool>>(result.StatusPrivilegeJson);

                return result;
            }


        }
        // Insert User
        public async Task<string> InsertSettingsData(StaffMaster parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@UserIDValue", Convert.ToInt32(parm.UserID), DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@Name", parm.Name, DbType.String, ParameterDirection.Input, -1);
            param.Add("@Designation", parm.Designation, DbType.String, ParameterDirection.Input, -1);
            param.Add("@PhoneNumber", parm.PhoneNumber, DbType.String, ParameterDirection.Input, -1);
            param.Add("@UserName", parm.Username, DbType.String, ParameterDirection.Input, -1);
            param.Add("@Password", parm.Password, DbType.String, ParameterDirection.Input, -1);
            param.Add("@PrivilegeJson", parm.Features.ToJson(), DbType.String, ParameterDirection.Input, -1);

            param.Add("@StatusPrivilegeJson", parm.JobStatusPrivileges.ToJson(), DbType.String, ParameterDirection.Input, -1);

            param.Add("@CreatedBy", Convert.ToInt32(parm.CreatedBy), DbType.Int32, ParameterDirection.Input, -1);

            param.Add("@CreatedOn", DateTime.Now, DbType.DateTime, ParameterDirection.Input, -1);


            using (var Connection = GetConnection())
            {
                string Result = await Connection.ExecuteScalarAsync<string>("InsertSettingsData", param, null, null, CommandType.StoredProcedure);
                return Result;
            }

        }
        public async Task<string> InsertSettingsDataForSalesPOS(StaffMaster parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@UserIDValue", Convert.ToInt32(parm.ID), DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@Name", parm.Name, DbType.String, ParameterDirection.Input, -1);
            param.Add("@Designation", parm.Designation, DbType.String, ParameterDirection.Input, -1);
            param.Add("@PhoneNumber", parm.PhoneNumber, DbType.String, ParameterDirection.Input, -1);
            param.Add("@UserName", parm.Username, DbType.String, ParameterDirection.Input, -1);
            param.Add("@Password", parm.Password, DbType.String, ParameterDirection.Input, -1);
            param.Add("@PrivilegeJson", parm.UserPrivilages, DbType.String, ParameterDirection.Input, -1);

            param.Add("@StatusPrivilegeJson", parm.JobStatusPrivileges.ToJson(), DbType.String, ParameterDirection.Input, -1);

            param.Add("@CreatedBy", Convert.ToInt32(parm.CreatedBy), DbType.Int32, ParameterDirection.Input, -1);

            param.Add("@CreatedOn", DateTime.Now, DbType.DateTime, ParameterDirection.Input, -1);
            param.Add("@SalesPosId", parm.SalesPosId, DbType.String, ParameterDirection.Input, -1);

            using (var Connection = GetConnection())
            {
                string Result = await Connection.ExecuteScalarAsync<string>("InsertSettingsDataForSalesPOS", param, null, null, CommandType.StoredProcedure);
                return Result;
            }

        }

        #region Insert New Company
        //Insert Shop 
        public async Task<string> NewCompanyRegistration(NewCompanyModel parm)
        {
            DynamicParameters param = new DynamicParameters();


            param.Add("@Name", parm.Name);
            param.Add("@PhoneNumber", parm.PhoneNumber);
            param.Add("@UserName", parm.Username);
            param.Add("@Password", parm.Password);
            param.Add("@PrivilegeJson", GetShopFunctionality().ToJson());
            param.Add("@StatusPrivilegeJson", GetShopDefaultStatus().ToJson());
            //param.Add("@CreatedBy", parm.CreatedBy);
            param.Add("@CreatedOn", DateTime.Now);
            //param.Add("@BranchId", parm.BranchID);
            param.Add("@ShopName", parm.ShopName);
            param.Add("@Place", parm.Place);
            param.Add("@BranchCode", parm.BranchCode);


            using (var Connection = GetConnection())
            {
                string result = await Connection.ExecuteScalarAsync<string>("NewCompanyRegistration", param, null, null, CommandType.StoredProcedure);
                return result;
            }

        }


        #endregion

        #region Insert Shop
        //Insert Shop 
        public async Task<string> InsertShop(InsertShop parm)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@Id", parm.ID);
            param.Add("@Name", parm.Name);
            param.Add("@PhoneNumber", parm.PhoneNumber);
            param.Add("@UserName", parm.Username);
            param.Add("@Password", parm.Password);
            param.Add("@PrivilegeJson", GetShopFunctionality().ToJson());
            param.Add("@StatusPrivilegeJson", GetShopDefaultStatus().ToJson());
            param.Add("@CreatedBy", parm.CreatedBy);
            param.Add("@CreatedOn", DateTime.Now);
            //param.Add("@BranchId", parm.BranchID);
            param.Add("@ShopName", parm.ShopName);
            param.Add("@Place", parm.Place);
            param.Add("@BranchCode", parm.BranchCode);



            using (var Connection = GetConnection())
            {
                string result = await Connection.ExecuteScalarAsync<string>("InsertShop", param, null, null, CommandType.StoredProcedure);
                return result;
            }

        }

        public async Task<string> InsertShopForPOS(InsertShop parm)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@Id", parm.ID);
            param.Add("@Name", parm.Name);
            param.Add("@PhoneNumber", parm.PhoneNumber);
            param.Add("@UserName", parm.Username);
            param.Add("@Password", parm.Password);
            param.Add("@PrivilegeJson", GetShopFunctionality().ToJson());
            param.Add("@StatusPrivilegeJson", GetShopDefaultStatus().ToJson());
            param.Add("@CreatedBy", parm.CreatedBy);
            param.Add("@CreatedOn", DateTime.Now);
            //param.Add("@BranchId", parm.BranchID);
            param.Add("@ShopName", parm.ShopName);
            param.Add("@Place", parm.Place);
            param.Add("@BranchCode", parm.BranchCode);
            param.Add("@SalesPosId", parm.SalesPosId);




            using (var Connection = GetConnection())
            {
                string result = await Connection.ExecuteScalarAsync<string>("InsertShopForPOS", param, null, null, CommandType.StoredProcedure);
                return result;
            }

        }
        public async Task<string> DeleteShop(BranchIdParam parm)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@BranchId", parm.BranchId);

            param.Add("@UpdatedBy", parm.CreatedBy);
            param.Add("@UpdateOn", DateTime.Now);



            using (var Connection = GetConnection())
            {
                string result = await Connection.ExecuteScalarAsync<string>("DeleteShop", param, null, null, CommandType.StoredProcedure);
                return result;
            }

        }
        private IDictionary<StatusFunctionality, bool> GetShopDefaultStatus()
        {
            var status = new Dictionary<StatusFunctionality, bool>();

            foreach (var func in (StatusFunctionality[])Enum.GetValues(typeof(StatusFunctionality)))
            {
                status.Add(func, true);
            }

            return status;
        }

        private IDictionary<UserFunctionality, bool> GetShopFunctionality()
        {
            var status = new Dictionary<UserFunctionality, bool>();

            foreach (var func in (UserFunctionality[])Enum.GetValues(typeof(UserFunctionality)))
            {
                status.Add(func, true);
            }

            return status;
        }
        #endregion
        #region Insert Vendor
        public async Task<string> InsertVendor(InsertShop parm)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@Id", parm.ID);
            param.Add("@Name", parm.Name);
            param.Add("@PhoneNumber", parm.PhoneNumber);
            param.Add("@UserName", parm.Username);
            param.Add("@Password", parm.Password);
            param.Add("@PrivilegeJson", GetShopFunctionality().ToJson());
            param.Add("@StatusPrivilegeJson", GetShopDefaultStatus().ToJson());
            param.Add("@CreatedBy", parm.CreatedBy);
            param.Add("@CreatedOn", DateTime.Now);
            //param.Add("@BranchId", parm.BranchID);
            param.Add("@ShopName", parm.ShopName);
            param.Add("@Place", parm.Place);
            param.Add("@BranchCode", parm.BranchCode);



            using (var Connection = GetConnection())
            {
                string result = await Connection.ExecuteScalarAsync<string>("InsertVendor", param, null, null, CommandType.StoredProcedure);
                return result;
            }

        }
        #endregion
        #region Insert Branch
        //Insert Shop 
        public async Task<string> InsertBranch(BranchParams parm)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@Id", parm.BranchID);
            param.Add("@CompanyID", parm.CompanyID);
            param.Add("@Name", parm.Name);
            param.Add("@PhoneNumber", parm.PhoneNumber);
            param.Add("@UserName", parm.Username);
            param.Add("@Password", parm.Password);
            param.Add("@PrivilegeJson", GetShopFunctionality().ToJson());
            param.Add("@StatusPrivilegeJson", GetShopDefaultStatus().ToJson());
            param.Add("@CreatedBy", parm.CreatedBy);
            param.Add("@CreatedOn", DateTime.Now);
            //param.Add("@BranchId", parm.BranchID);
            param.Add("@ShopName", parm.ShopName);
            param.Add("@Place", parm.Place);
            param.Add("@BranchCode", parm.BranchCode);
            param.Add("@StaffID", parm.StaffID);


            using (var Connection = GetConnection())
            {
                string result = await Connection.ExecuteScalarAsync<string>("InsertBranch", param, null, null, CommandType.StoredProcedure);
                return result;
            }

        }


        #endregion
        #region Get Branch
        public async Task<IEnumerable<BranchMasterModel>> GetAllCompanyBranches(int BranchID)
        {

            if (BranchID < 1)
                throw new ArgumentNullException(nameof(BranchID));
            //var user = await GetCurrentUser(userId);
            //if (!user.IsAdmin)
            //    throw new DomainException("Access Denied");

            //if (string.IsNullOrEmpty(user.BranchID))
            //    throw new DomainException("Branch is not defined for the user");

            //string query = @"Select Id as BranchID,BranchName,BranchCode,Place,ContactNo from BranchMaster where shopID =@BranchID";
            //(Select ShopID from BranchMaster where Id = @BranchId)
            DynamicParameters param = new DynamicParameters();
            param.Add("@BranchID", Convert.ToInt32(BranchID), DbType.Int32, ParameterDirection.Input, -1);
            using (var connection = GetConnection())
            {
                var Branches = await connection.QueryAsync<BranchMasterModel>("GetAllCompanyBranches", param, null, null, CommandType.StoredProcedure);
                return Branches;
            }

        }
        #endregion

        #region Get Shop
        public async Task<IEnumerable<InsertShop>> GetAllUserShops(int userId)
        {

            if (userId < 1)
                throw new ArgumentNullException(nameof(userId));
            //var user = await GetCurrentUser(userId);
            //if (!user.IsAdmin)
            //    throw new DomainException("Access Denied");

            //if (string.IsNullOrEmpty(user.BranchID))
            //    throw new DomainException("Branch is not defined for the user");

            string query = @"SELECT        dbo.ShopMaster.ID, dbo.ShopMaster.SalesPOSUserID, dbo.ShopMaster.ShopName, dbo.BranchMaster.ID AS BranchID, dbo.BranchMaster.BranchName,dbo.BranchMaster.NatureType, dbo.BranchMaster.BranchCode, dbo.BranchMaster.Place, dbo.StaffMaster.Name, 
                         dbo.StaffMaster.Username, dbo.StaffMaster.CreatedBy, dbo.StaffMaster.PhoneNumber
FROM            dbo.StaffMaster INNER JOIN
                         dbo.BranchMaster ON dbo.StaffMaster.BranchID = dbo.BranchMaster.ID RIGHT OUTER JOIN
                         dbo.ShopMaster ON dbo.BranchMaster.ShopID = dbo.ShopMaster.ID
WHERE        (dbo.ShopMaster.ParentBranchID = (select top 1 BranchID from StaffMaster where id=" + userId + ")) AND dbo.BranchMaster.IsActive=1 AND dbo.StaffMaster.IsActive=1 AND dbo.BranchMaster.NatureType='Shop'";
            //(Select ShopID from BranchMaster where Id = @BranchId)

            using (var connection = GetConnection())
            {
                var shopinfos = await connection.QueryAsync<InsertShop>(query, new { UserID = userId });
                return shopinfos;
            }

        }
        public async Task<IEnumerable<InsertShop>> GetAllShopsOfBranch(int branchId)
        {

            if (branchId < 1)
                throw new ArgumentNullException(nameof(branchId));
            //var user = await GetCurrentUser(userId);
            //if (!user.IsAdmin)
            //    throw new DomainException("Access Denied");

            //if (string.IsNullOrEmpty(user.BranchID))
            //    throw new DomainException("Branch is not defined for the user");

            string query = @"SELECT        dbo.ShopMaster.ID, dbo.ShopMaster.SalesPOSUserID, dbo.ShopMaster.ShopName, dbo.BranchMaster.ID AS BranchID, dbo.BranchMaster.BranchName,dbo.BranchMaster.NatureType, dbo.BranchMaster.BranchCode, dbo.BranchMaster.Place, dbo.StaffMaster.Name, 
                         dbo.StaffMaster.Username, dbo.StaffMaster.CreatedBy, dbo.StaffMaster.PhoneNumber
            FROM dbo.StaffMaster INNER JOIN dbo.BranchMaster ON dbo.StaffMaster.BranchID = dbo.BranchMaster.ID RIGHT OUTER JOIN
            dbo.ShopMaster ON dbo.BranchMaster.ShopID = dbo.ShopMaster.ID
            WHERE (dbo.ShopMaster.ParentBranchID = " + branchId + ") AND dbo.BranchMaster.IsActive=1 AND dbo.StaffMaster.IsActive=1 " +
"           AND dbo.BranchMaster.NatureType='Shop'";
            //(Select ShopID from BranchMaster where Id = @BranchId)

            using (var connection = GetConnection())
            {
                var shopinfos = await connection.QueryAsync<InsertShop>(query);
                return shopinfos;
            }

        }



        public async Task<IEnumerable<InsertShop>> GetAllVendorsForDistribution(int BranchID)
        {



            string query = @"SELECT        dbo.ShopMaster.ID, dbo.ShopMaster.ShopName, dbo.BranchMaster.ID AS BranchID, dbo.BranchMaster.BranchName,dbo.BranchMaster.NatureType, dbo.BranchMaster.BranchCode, dbo.BranchMaster.Place, dbo.StaffMaster.Name, 
                         dbo.StaffMaster.Username, dbo.StaffMaster.CreatedBy, dbo.StaffMaster.PhoneNumber
FROM            dbo.StaffMaster INNER JOIN
                         dbo.BranchMaster ON dbo.StaffMaster.BranchID = dbo.BranchMaster.ID RIGHT OUTER JOIN
                         dbo.ShopMaster ON dbo.BranchMaster.ShopID = dbo.ShopMaster.ID
WHERE        (dbo.ShopMaster.ParentBranchID = " + BranchID + ") AND dbo.BranchMaster.IsActive=1 AND dbo.StaffMaster.IsActive=1 AND dbo.BranchMaster.NatureType='Vendor'";
            //(Select ShopID from BranchMaster where Id = @BranchId)

            using (var connection = GetConnection())
            {
                var shopinfos = await connection.QueryAsync<InsertShop>(query);
                return shopinfos;
            }

        }
        #endregion

        //Get All BranchUsers
        public async Task<IEnumerable<BranchUserModel>> GetBranchUsers(BranchModel branch)
        {
            if (string.IsNullOrEmpty(branch.BranchID))
                throw new ArgumentNullException("Branch Id is required");

            string Query = @"SELECT        dbo.StaffMaster.Name,dbo.StaffMaster.Designation, dbo.UserTypeMaster.UserType, dbo.StaffMaster.IsAdmin, dbo.StaffMaster.PrivilegeJson,dbo.StaffMaster.StatusPrivilegeJson, dbo.StaffMaster.PhoneNumber, dbo.StaffMaster.Username, dbo.StaffMaster.ID  as UserID, 
                         dbo.BranchMaster.BranchName, dbo.StaffMaster.BranchID
FROM            dbo.BranchMaster LEFT OUTER JOIN
                         dbo.StaffMaster ON dbo.BranchMaster.ID = dbo.StaffMaster.BranchID LEFT OUTER JOIN
                         dbo.UserTypeMaster ON dbo.StaffMaster.UserType = dbo.UserTypeMaster.ID
WHERE    dbo.StaffMaster.IsActive=1 AND dbo.StaffMaster.BranchID =" + branch.BranchID;
            //in((select ID from branchMaster where ShopID=(select ShopID from branchmaster where id=" + branch.BranchID + ")))";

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

        public async Task<IEnumerable<UserIdIntegrationModel>> GetBranchUsersForIntegration(int branchId)
        {


            string Query = @"SELECT dbo.StaffMaster.ID  as UserID,Name as FirstName,PhoneNumber as MobileNo,'staff' as UserType FROM dbo.StaffMaster 
            WHERE dbo.StaffMaster.IsActive=1 AND  dbo.StaffMaster.UserType!=11  AND dbo.StaffMaster.BranchID =" + branchId;
            //in((select ID from branchMaster where ShopID=(select ShopID from branchmaster where id=" + branch.BranchID + ")))";

            using (var Connection = GetConnection())
            {
                var branchUsers = await Connection.QueryAsync<UserIdIntegrationModel>(Query);


                return branchUsers;
            }
        }


        public async Task<ThirdPartySellerRegistrationParam> GetBranchDataForTobeOnlineIntegration(int branchId)
        {


            string query = @"SELECT top 1 dbo.BranchMaster.BranchName AS ShopName,dbo.BranchMaster.Id as ConnectedId, dbo.BranchMaster.ContactNo AS MobileNo, dbo.StaffMaster.ID AS UserId,dbo.StaffMaster.Name AS FirstName 
            FROM   dbo.BranchMaster RIGHT OUTER JOIN dbo.StaffMaster ON dbo.BranchMaster.ID = dbo.StaffMaster.BranchID WHERE (dbo.StaffMaster.UserType = 11) AND (dbo.BranchMaster.ID = " + branchId + ");" +
            "SELECT dbo.StaffMaster.ID  as ConnectedId,Username,Name as FirstName,SalesPOSUserId,PhoneNumber as MobileNo,'staff' as UserType FROM dbo.StaffMaster WHERE dbo.StaffMaster.IsActive=1 AND  dbo.StaffMaster.UserType!=11  " +
            " AND dbo.StaffMaster.BranchID =" + branchId + ";SELECT dbo.ShopMaster.ID as ConnectedId, dbo.ShopMaster.SalesPOSUserID, dbo.ShopMaster.ShopName as FirstName,dbo.StaffMaster.Username," +
            "dbo.StaffMaster.PhoneNumber as MobileNo FROM dbo.StaffMaster INNER JOIN dbo.BranchMaster ON dbo.StaffMaster.BranchID = dbo.BranchMaster.ID RIGHT OUTER JOIN " +
            "dbo.ShopMaster ON dbo.BranchMaster.ShopID = dbo.ShopMaster.ID WHERE(dbo.ShopMaster.ParentBranchID = " + branchId + ") AND dbo.BranchMaster.IsActive = 1 " +
            "AND dbo.StaffMaster.IsActive = 1 AND dbo.BranchMaster.NatureType = 'Shop'";
            //in((select ID from branchMaster where ShopID=(select ShopID from branchmaster where id=" + branch.BranchID + ")))";
            ThirdPartySellerRegistrationParam thirdPartySellerRegistrationParam = new ThirdPartySellerRegistrationParam();
            using (var Connection = GetConnection())
            {
                using (var multi = await Connection.QueryMultipleAsync(query))
                {
                    thirdPartySellerRegistrationParam = await multi.ReadFirstOrDefaultAsync<ThirdPartySellerRegistrationParam>();
                    thirdPartySellerRegistrationParam.UserList = await multi.ReadAsync<TobeOnlineUserParam>();
                    thirdPartySellerRegistrationParam.ShopListForIntegration = await multi.ReadAsync<TobeOnlineUserParam>();
                }
            }
            return thirdPartySellerRegistrationParam;
        }



        //Get All shopmasters
        public async Task<IEnumerable<ShopMaster>> GetShops()
        {
            string Query = @"select ID as ShopID,ShopName from shopmaster where isactive='true'";
            using (var Connection = GetConnection())
            {
                var shopmasters = await Connection.QueryAsync<ShopMaster>(Query);
                return shopmasters;
            }
        }
        //Get All branches
        public async Task<IEnumerable<BranchMaster>> GetBranches(int ShopID)
        {
            using (var Connection = GetConnection())
            {
                string Query = @"select ID as BranchID,BranchName from BranchMaster where isactive='true' And ShopID=" + ShopID;
                var branches = await Connection.QueryAsync<BranchMaster>(Query);
                return branches;
            }
        }
        public async Task<BranchProfileModel> GetBranchProfile(int BranchID)
        {
            using (var Connection = GetConnection())
            {
                string Query = @"SELECT       ID,BranchName, BranchCode, BranchAddress, ContactNo as SMSNumber, Place, District, CustomerCare,
                (select Top 1 Name from  StaffMaster where BranchID=BranchMaster.ID and IsAdmin=1) as AdminName,(select Top 1 Username from  StaffMaster where BranchID=BranchMaster.ID and IsAdmin=1) as Username
                FROM            BranchMaster  Where ID=" + BranchID;
                var branchProfile = await Connection.QueryFirstOrDefaultAsync<BranchProfileModel>(Query);
                return branchProfile;
            }
        }

        #region Get / Update Company Configuration

        public async Task<string> SetFeatureConfiguration(FeatureConfigRequest request)
        {
            request.Validate();
            using (var Connection = GetConnection())
            {

                try
                {
                    string userQuery = @"Update StaffMaster set 
                                                ConfigurationJson =@ConfigureJson where Id = @UserId";

                    var t2 = await Connection.ExecuteAsync(userQuery, new
                    {
                        UserId = request.UserId,
                        ConfigureJson = request.ConfigureJson
                    });

                    return GeneralDTO.SuccessMessage;
                }
                catch (Exception)
                {
                    throw;
                }
            }

        }

        public async Task<string> GetFeatureConfiguration(int userId)
        {
            if (userId < 1)
                throw new DomainException("User Id required");

            using (var Connection = GetConnection())
            {
                string query = @"select ConfigurationJson from StaffMaster where Id = @UserId";

                var result = await Connection.QueryFirstOrDefaultAsync<string>(query, new { UserId = userId });
                return result;
            }
        }
        #endregion

        #region BranchUpdate
        public async Task<string> UpdateBranchProfile(BranchProfileEdit parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@ID", Convert.ToInt32(parm.ID), DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@BranchName", parm.BranchName, DbType.String, ParameterDirection.Input, -1);
            param.Add("@BranchAddress", parm.BranchAddress, DbType.String, ParameterDirection.Input, -1);
            param.Add("@BranchCode", parm.BranchCode, DbType.String, ParameterDirection.Input, -1);
            param.Add("@ContactNo", parm.SMSNumber, DbType.String, ParameterDirection.Input, -1);
            param.Add("@Place", parm.Place, DbType.String, ParameterDirection.Input, -1);
            param.Add("@District", parm.District, DbType.String, ParameterDirection.Input, -1);

            param.Add("@CustomerCare", parm.CustomerCare, DbType.String, ParameterDirection.Input, -1);

            param.Add("@AdminName", (parm.AdminName), DbType.String, ParameterDirection.Input, -1);
            param.Add("@UpdatedBy", parm.UpdatedBy, DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@UpdatedOn", DateTime.Now, DbType.DateTime, ParameterDirection.Input, -1);


            using (var Connection = GetConnection())
            {
                string Result = await Connection.ExecuteScalarAsync<string>("UpdateBranchProfile", param, null, null, CommandType.StoredProcedure);
                return Result;
            }

        }

        public async Task<int> UpdateThirdPartIdOnBranch(int thirdPartyId, int branchId)
        {
            string query = @"update BranchMaster set PaymentThirdPartyId=" + thirdPartyId + " where id=" + branchId;
            using (var Connection = GetConnection())
            {
                return await Connection.ExecuteAsync(query);
            }
        }

        public async Task<IEnumerable<BranchIdParam>> GetBranchDetailsForBillGeneration()
        {
            string query = @"select distinct BranchId from SubscriptionDetails";
            using (var Connection = GetConnection())
            {
                return await Connection.QueryAsync<BranchIdParam>(query);
            }
        }

        public async Task<ThirdPartySellerRegistrationParam> GetBranchAndUserDetailsForSellerRegistration(int branchId)
        {
            string query = @"SELECT dbo.BranchMaster.BranchName AS ShopName, dbo.BranchMaster.ContactNo AS MobileNo, dbo.StaffMaster.ID AS UserId,dbo.StaffMaster.Name AS FirstName
FROM   dbo.BranchMaster RIGHT OUTER JOIN
           dbo.StaffMaster ON dbo.BranchMaster.ID = dbo.StaffMaster.BranchID
WHERE (dbo.StaffMaster.UserType = 11) AND (dbo.BranchMaster.ID = " + branchId + ")";
            using (var Connection = GetConnection())
            {
                return await Connection.QueryFirstOrDefaultAsync<ThirdPartySellerRegistrationParam>(query);
            }
        }

        public async Task<ThirdPartyUserRegisterParam> GetUserDetailsForUserRegistrationForSeller(UserIDParam userIDParam)
        {
            string query = @"SELECT JSON_VALUE(dbo.BranchMaster.SalesPOSSettings, '$.SellerUnique') AS SellerUUID,dbo.BranchMaster.BranchName AS ShopName, dbo.BranchMaster.ContactNo AS MobileNo, dbo.StaffMaster.Name AS FirstName, (CASE WHEN dbo.StaffMaster.UserType = 11 THEN 'admin' ELSE 'user'  END) AS UserType
FROM   dbo.BranchMaster RIGHT OUTER JOIN
           dbo.StaffMaster ON dbo.BranchMaster.ID = dbo.StaffMaster.BranchID
WHERE (dbo.StaffMaster.ID =  " + userIDParam.UserID + ")";
            using (var Connection = GetConnection())
            {
                return await Connection.QueryFirstOrDefaultAsync<ThirdPartyUserRegisterParam>(query);
            }
        }
        #endregion

        public async Task<string> DeactivateStaffFaterOTPVerification(string phoneNumber, string otp)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@PhoneNumber", phoneNumber, DbType.Int32, ParameterDirection.Input, -1);
            param.Add("@OTP", otp, DbType.String, ParameterDirection.Input, -1);


            using (var Connection = GetConnection())
            {
                string Result = await Connection.ExecuteScalarAsync<string>("DeactivateStaffFaterOTPVerification", param, null, null, CommandType.StoredProcedure);
                return Result;
            }

        }

        public async Task<IEnumerable<ThirdPartyBillingUserParam>> GetBranchUserForPaymentThirdPartyIntegration()
        {
            using (var Connection = GetConnection())
            {
                string Query = @"SELECT ID,BranchName, ContactNo FROM BranchMaster  Where IsShop=0 and PaymentThirdPartyId is null ";
                var branchUsers = await Connection.QueryAsync<ThirdPartyBillingUserParam>(Query);
                return branchUsers;
            }
        }

        public async Task<bool> CheckUsernameAndPasswordExist(string userName, string password)
        {

            string query = @"select Count(Id) from StaffMaster where Username='" + userName + "' and IsActive=1";

            if (password != "" && password != null)
            {
                query += " and Password='" + password + "'";
            }

            using (var db = GetConnection())
            {
                int result = await db.QueryFirstOrDefaultAsync<int>(query);
                return result > 0 ? true : false;
            }
        }
        #region ServicenearBill

        public async Task<string> InsertIntoServicenearBill(ServicenearBillParam parm)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@BranchId", parm.BranchId);
            param.Add("@BillForMonth", parm.BillForMonth);
            param.Add("@BillAmount", parm.BillAmount);
            param.Add("@Discount", parm.Discount);
            param.Add("@ThirdPartyId", parm.ThirdPartyId);
            param.Add("@CreatedBy", parm.CreatedBy);
            param.Add("@BillDetails", parm.BillDetails);

            using (var Connection = GetConnection())
            {
                string result = await Connection.ExecuteScalarAsync<string>("InsertIntoServicenearBill", param, null, null, CommandType.StoredProcedure);
                return result;
            }

        }

        public async Task<string> UpdatePaymentStatusOfBill(int id)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@Id", id);
            using (var Connection = GetConnection())
            {
                string result = await Connection.ExecuteScalarAsync<string>("UpdatePaymentStatusOfBill", param, null, null, CommandType.StoredProcedure);
                return result;
            }

        }
        public async Task<int> UpdateSalesPOSSettingsForBranch(string salesPosSettings, int branchId, string whatsappSettings)
        {
            string query = @"update BranchMaster set SalesPOSSettings='" + salesPosSettings.ToString() + "',WhatAppTemplateSettings='" + whatsappSettings + "',UpdatedOn='" + DateTime.Now.ToString("yyyy-MM-dd") + "' where  id=" + branchId;
            using (var Connection = GetConnection())
            {
                return await Connection.ExecuteAsync(query);
            }
        }
        public async Task<int> UpdateSalesPOSUserIdForBranch(int salesPosId, int userId)
        {
            string query = @"update StaffMaster set SalesPOSUserId=" + salesPosId + ",UpdatedOn='" + DateTime.Now.ToString("yyyy-MM-dd") + "' where  id=" + userId;
            using (var Connection = GetConnection())
            {
                return await Connection.ExecuteAsync(query);
            }
        }

        public async Task<ServicenearPostModel> GetStaffIdAndBranchIdForSalesPOS(ServiceNearIdGetParams serviceNearIdGetParams)
        {
            if (serviceNearIdGetParams == null)
                throw new ArgumentNullException(nameof(serviceNearIdGetParams));

            DynamicParameters param = new DynamicParameters();

            param.Add("@SellerUnique", serviceNearIdGetParams.SellerUniqueValue);
            param.Add("@UserUnique", serviceNearIdGetParams.UserUniqueValue);


            using (var Connection = GetConnection())
            {
                return await Connection.QueryFirstOrDefaultAsync<ServicenearPostModel>("GetStaffIdAndBranchIdForSalesPOS", param, null, null, CommandType.StoredProcedure);

            }
        }
        public async Task<string> GetShopIdForSalesPOS(string ShopUnique)
        {
            if (ShopUnique == null)
                throw new ArgumentNullException(ShopUnique);
            string query = "";
            query = @"SELECT ID FROM ShopMaster WHERE SalesPOSUserID = '" + ShopUnique + "'";
            using (var Connection = GetConnection())
            {
                return await Connection.ExecuteScalarAsync<string>(query);
            }


        }
        public async Task<int> UpdateSalesPOSUserIdForShop(int salesPosId, int shopId)
        {
            string query = @"update ShopMaster set SalesPOSUserID=" + salesPosId + " where  id=" + shopId;
            using (var Connection = GetConnection())
            {
                return await Connection.ExecuteAsync(query);
            }
        }

        public async Task<string> UpdateIntegratedBranchUsersSalesPosId(string shopList)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@branchUserList", shopList);

            using (var Connection = GetConnection())
            {
                string result = await Connection.ExecuteScalarAsync<string>("UpdateIntegratedBranchUsersSalesPosId", param, null, null, CommandType.StoredProcedure);
                return result;
            }

        }

        public async Task<string> UpdateIntegratedShopMasterSalesPosId(string shopList)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@shopMasterList", shopList);

            using (var Connection = GetConnection())
            {
                string result = await Connection.ExecuteScalarAsync<string>("UpdateIntegratedShopMasterSalesPosId", param, null, null, CommandType.StoredProcedure);
                return result;
            }

        }
        #endregion

    }
}
