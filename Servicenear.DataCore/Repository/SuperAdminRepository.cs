using Business.Shared.Security;
using Business.Shared.Serialization;
using Dapper;
using Framework.Shared;
using Microsoft.Extensions.Configuration;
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
    public class SuperAdminRepository : ConnectionBase, ISuperAdminRepository
    {

        #region Ctor
        public SuperAdminRepository(IConfiguration configuration) : base(configuration)
        {

        }
        public SuperAdminRepository(string connectionstring) : base(connectionstring)
        {

        }
        //public SuperAdminRepository(IDbConnection Connection) : base(Connection)
        //{

        //}
        #endregion

        public async Task<CurrentUser> SuperAdminLoginAsync(LoginSearchParams parms, string LastUpdateDate)
        {
            DynamicParameters LoginParms = new DynamicParameters();
            LoginParms.Add("@UserName", parms.UserName, DbType.String, ParameterDirection.Input, -1);
            LoginParms.Add("@Password", parms.Password, DbType.String, ParameterDirection.Input, -1);
            string query = @"SELECT     dbo.StaffMaster.Name as Username, dbo.StaffMaster.Password,dbo.StaffMaster.IsPin , dbo.StaffMaster.BranchID, dbo.BranchMaster.BranchCode, dbo.StaffMaster.ID AS UserID, dbo.ShopMaster.ShopName,dbo.ShopMaster.ParentBranchID, dbo.StaffMaster.IsAdmin, dbo.StaffMaster.IsShop, dbo.StaffMaster.ConfigurationJson,
                      dbo.ShopMaster.Address, dbo.ShopMaster.Id AS ShopId,dbo.BranchMaster.EcomSellerID,dbo.BranchMaster.BranchName,dbo.BranchMaster.Place, dbo.StaffMaster.PrivilegeJson AS UserPermissionsJson, dbo.StaffMaster.StatusPrivilegeJson,dbo.BranchMaster.CreatedOn as RegisteredDate,dbo.BranchMaster.BranchType
                      FROM         dbo.BranchMaster LEFT OUTER JOIN
                      dbo.ShopMaster ON dbo.BranchMaster.ShopID = dbo.ShopMaster.ID AND dbo.BranchMaster.ShopID = dbo.ShopMaster.ID AND dbo.BranchMaster.ShopID = dbo.ShopMaster.ID RIGHT OUTER JOIN
                      dbo.StaffMaster ON dbo.BranchMaster.ID = dbo.StaffMaster.BranchID
                      WHERE        (dbo.StaffMaster.IsActive=1) AND (dbo.StaffMaster.Username =@UserName) AND (dbo.StaffMaster.Password = @Password) AND (dbo.StaffMaster.UserType=17)";


            using (var Connection = GetConnection())
            {
                LoginModel loginUser = await Connection.QueryFirstOrDefaultAsync<LoginModel>(query, LoginParms);

                if (loginUser == null)
                    throw new DomainException("Username/password is incorrect");
                bool IsnewCustomer = false;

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
                    NewUser = IsnewCustomer,
                    BranchType = loginUser.BranchType,
                    RegisterdDate = loginUser.RegisteredDate,
                    Configuration = loginUser.ConfigurationJson,
                    Functionalities = JsonSeralization.DeSeralize<Dictionary<UserFunctionality, bool>>(loginUser.UserPermissionsJson),
                    JobStatusPrivileges = JsonSeralization.DeSeralize<Dictionary<StatusFunctionality, bool>>(loginUser.StatusPrivilegeJson),
                };
                return currentUser;
            }
        }
        //Get All UsersForSuperAdmin
        public async Task<IEnumerable<BranchUserModel>> GetUsersForSuperAdmin(BranchModel branch)
        {
            if (string.IsNullOrEmpty(branch.BranchID))
                throw new ArgumentNullException("Branch Id is required");

            string Query = @"SELECT        dbo.StaffMaster.Name,dbo.StaffMaster.Designation, dbo.UserTypeMaster.UserType, dbo.StaffMaster.IsAdmin, dbo.StaffMaster.PrivilegeJson,dbo.StaffMaster.StatusPrivilegeJson, dbo.StaffMaster.PhoneNumber, dbo.StaffMaster.Username, dbo.StaffMaster.ID  as UserID, 
                         dbo.BranchMaster.BranchName, dbo.StaffMaster.BranchID
FROM            dbo.BranchMaster LEFT OUTER JOIN
                         dbo.StaffMaster ON dbo.BranchMaster.ID = dbo.StaffMaster.BranchID LEFT OUTER JOIN
                         dbo.UserTypeMaster ON dbo.StaffMaster.UserType = dbo.UserTypeMaster.ID
WHERE    dbo.StaffMaster.IsActive=1 ";
            Query += " AND dbo.StaffMaster.BranchID in (select ID from BranchMaster where shopID =(select top 1 ShopID from BranchMaster where id=" + branch.BranchID + "))";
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

        //Create BranchUser
        public async Task<string> MakeSuperAdmin(SuperAdminModel StaffMasterModel)
        {

            try
            {
                if (StaffMasterModel == null) return "Failed";
                DynamicParameters param = new DynamicParameters();

                param.Add("@CurrentUserID", (StaffMasterModel.CurrentUserID), DbType.String, ParameterDirection.Input, -1);
                param.Add("@Name", StaffMasterModel.Name, DbType.String, ParameterDirection.Input, -1);
                param.Add("@SuperAdminName", StaffMasterModel.SuperAdminName, DbType.String, ParameterDirection.Input, -1);
                param.Add("@Username", StaffMasterModel.Username, DbType.String, ParameterDirection.Input, -1);
                param.Add("@Password", StaffMasterModel.Password, DbType.String, ParameterDirection.Input, -1);

                param.Add("@SuperAdminUsername", (StaffMasterModel.SuperAdminUsername), DbType.String, ParameterDirection.Input, -1);
                param.Add("@SuperAdminPassword", (StaffMasterModel.SuperAdminPassword), DbType.String, ParameterDirection.Input, -1);
                param.Add("@UpdatedOn", DateTime.Now, DbType.DateTime, ParameterDirection.Input, -1);
                param.Add("@BranchID", Convert.ToInt32(StaffMasterModel.BranchID), DbType.Int32, ParameterDirection.Input, -1);
                //param.Add("@BillHeaderInsert", HeadetDT);
                //param.Add("@BillDetailsInsert", DetailsDT);

                using (var Connection = GetConnection())
                {
                    var result = await Connection.ExecuteScalarAsync("MakeSuperAdmin", param, null, null, CommandType.StoredProcedure);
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



    }
}
