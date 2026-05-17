
using Ecommerse.ModelCore.Models;
using Servicenear.ModelCore.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Servicenear.DataCore.IRepository
{
    public interface IStaffRepository
    {
        Task<BranchIdAndUserIdDataModel> getBranchIdByUserNameAndPassword(string userName, string password);
        Task<CurrentUser> LoginAsync(LoginSearchParams parms, string LastUpdateDate);
        Task<CurrentUser> LoginProcessWithKey(LoginSearchParams parms, string LastUpdateDate);
        Task<string> GetUserSettingsForLoginAsync(int UserID);
        Task<IEnumerable<StaffModel>> GetStaffAsync(SearchParms parms);
        Task<IEnumerable<string>> InsertStaff(StaffMaster Staff);
        Task<IEnumerable<UserTypes>> GetUserTypes(BranchModel branch);
        Task<IEnumerable<UserTypes>> GetUserTypesForUserManagement();
        Task<IEnumerable<ShopMaster>> GetShops();
        Task<IEnumerable<BranchMaster>> GetBranches(int ShopID);
        Task<string> CreateBranchUser(StaffMaster StaffMasterModel);
        Task<string> UpdateBranchUser(StaffMasterUpdateModel StaffMasterModel);

        Task<string> DeleteUserByID(StaffDeleteModel StaffMasterModel);
        Task<IEnumerable<BranchUserModel>> GetBranchUsers(BranchModel branch);
        Task<IEnumerable<UserIdIntegrationModel>> GetBranchUsersForIntegration(int branchId);
        //Task<IEnumerable<TobeOnlineUserParam>> GetBranchUsersForTobeOnlineIntegration(int branchId);
        Task<ThirdPartySellerRegistrationParam> GetBranchDataForTobeOnlineIntegration(int branchId);
        Task<string> UpdateBranchUserStatus(UserStatusUpdateParams UpdateModel);
        Task<string> UpdateBranchUserPassword(UserPasswordParams UpdateModel);
        Task<string> ChangeUserPasscode(PasscodeParams UpdateModel);
        Task<IEnumerable<SettingsModel>> GetMasterSettingsAsync(BranchModel Branch);
        Task<IEnumerable<DefaultPermissionsModel>> GetDefaultSettingsAsync(BranchModel Branch);
        Task<StaffSettingsModel> GetUserSettingsAsync(UserParams User);
        Task<string> InsertSettingsData(StaffMaster parm);
        Task<string> InsertSettingsDataForSalesPOS(StaffMaster parm);
        Task<string> InsertShop(InsertShop parm);
        Task<string> InsertShopForPOS(InsertShop parm);
        Task<string> InsertVendor(InsertShop parm);
        Task<IEnumerable<InsertShop>> GetAllUserShops(int userId);
        Task<IEnumerable<InsertShop>> GetAllShopsOfBranch(int branchId);
        Task<IEnumerable<InsertShop>> GetAllVendorsForDistribution(int BranchID);
        Task<string> NewCompanyRegistration(NewCompanyModel parm);
        Task<string> DeleteShop(BranchIdParam parm);
        Task<int> UserExistsCheck(string PhoneNumber);

        Task<string> SetFeatureConfiguration(FeatureConfigRequest request);
        Task<string> GetFeatureConfiguration(int userId);
        Task<string> InsertBranch(BranchParams parm);
        Task<IEnumerable<BranchMasterModel>> GetAllCompanyBranches(int BranchID);
        Task<BranchProfileModel> GetBranchProfile(int BranchID);
        Task<string> UpdateBranchProfile(BranchProfileEdit parm);
        Task<string> SaveGeneratedOTP(OTPParam parm);
        Task<string> CompareOTP(OTPParam parm);
        Task<int> UpdateThirdPartIdOnBranch(int thirdPartyId, int branchId);
        Task<string> DeactivateStaffFaterOTPVerification(string PhoneNumber, string OTP);
        Task<IEnumerable<ThirdPartyBillingUserParam>> GetBranchUserForPaymentThirdPartyIntegration();
        Task<IEnumerable<BranchIdParam>> GetBranchDetailsForBillGeneration();
        Task<ThirdPartySellerRegistrationParam> GetBranchAndUserDetailsForSellerRegistration(int branchId);
        Task<ThirdPartyUserRegisterParam> GetUserDetailsForUserRegistrationForSeller(UserIDParam userIDParam);
        Task<bool> CheckUsernameAndPasswordExist(string userName, string password);
        Task<string> InsertIntoServicenearBill(ServicenearBillParam parm);
        Task<string> UpdatePaymentStatusOfBill(int id);
        Task<int> UpdateSalesPOSSettingsForBranch(string salesPosSettings, int branchId,string whatsappSettings);
        Task<int> UpdateSalesPOSUserIdForBranch(int salesPosId, int userId);
        Task<ServicenearPostModel> GetStaffIdAndBranchIdForSalesPOS(ServiceNearIdGetParams serviceNearIdGetParams);
        Task<string> GetShopIdForSalesPOS(string ShopUnique);
        Task<int> UpdateSalesPOSUserIdForShop(int salesPosId, int shopId);

        Task<string> UpdateIntegratedBranchUsersSalesPosId(string branchUserList);
        Task<string> UpdateIntegratedShopMasterSalesPosId(string shopList);

    }
}
