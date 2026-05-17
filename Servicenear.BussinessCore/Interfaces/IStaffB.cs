using Ecommerse.ModelCore.Models;
using Servicenear.ModelCore.Models;
using System.Collections.Generic;
using System.Threading.Tasks;



namespace Servicenear.BussinessCore.Interfaces
{
    public interface IStaffB
    {
        Task<BranchIdAndUserIdDataModel> getBranchIdByUserNameAndPassword(string userName, string password);
        Task<CurrentUser> LoginAsync(LoginSearchParams parms, string LastUpdateDate);
        Task<CurrentUser> LoginProcessWithKey(LoginSearchParams parms, string LastUpdateDate);
        Task<IEnumerable<StaffModel>> GetStaffAsync(SearchParms parms);
        Task<IEnumerable<UserTypes>> GetUserTypes(BranchModel branch);
        Task<IEnumerable<UserTypes>> GetUserTypesForUserManagement();
        Task<IEnumerable<string>> InsertStaff(StaffMaster staff);
        Task<IEnumerable<BranchMaster>> GetBranches(int ShopID);
        Task<IEnumerable<ShopMaster>> GetShops();
        Task<string> CreateBranchUser(StaffMaster staff);
        Task<string> UpdateBranchUser(StaffMasterUpdateModel staff);

        Task<string> DeleteUserByID(StaffDeleteModel staff);
        Task<IEnumerable<BranchUserModel>> GetBranchUsers(BranchModel branch);
        Task<IEnumerable<UserIdIntegrationModel>> GetBranchUsersForIntegration(int branchId);
        //Task<IEnumerable<TobeOnlineUserParam>> GetBranchUsersForTobeOnlineIntegration(int branchId);
        Task<ThirdPartySellerRegistrationParam> GetBranchDataForTobeOnlineIntegration(int branchId);
        Task<string> UpdateBranchUserStatus(UserStatusUpdateParams staff);
        Task<string> UpdateBranchUserPassword(UserPasswordParams staff);
        Task<string> ChangeUserPasscode(PasscodeParams staff);
        Task<IEnumerable<SettingsModel>> GetMasterSettingsAsync(BranchModel Shop);
        Task<string> InsertSettingsData(StaffMaster parm);
        Task<string> InsertSettingsDataForSalesPOS(StaffMaster parm);
        Task<string> InsertShop(InsertShop parm);
        Task<string> InsertShopForPOS(InsertShop parm);
        Task<string> DeleteShop(BranchIdParam parm);
        Task<string> InsertVendor(InsertShop parm);
        Task<StaffSettingsModel> GetUserSettingsAsync(UserParams user);
        Task<string> NewCompanyRegistration(NewCompanyModel parm);
        Task<IEnumerable<InsertShop>> GetAllShops(int userId);
        Task<IEnumerable<InsertShop>> GetAllVendorsForDistribution(int branchID);

        Task<int> UserExistsCheck(string PhoneNumber);

        Task<string> SetFeatureConfiguration(FeatureConfigRequest request);
        Task<string> GetFeatureConfiguration(int userId);
        Task<string> InsertBranch(BranchParams parm);
        Task<IEnumerable<BranchMasterModel>> GetAllCompanyBranches(int BranchID);
        Task<BranchProfileModel> GetBranchProfile(int BranchID);
        Task<string> UpdateBranchProfile(BranchProfileEdit BranchID);
        Task<string> SaveGeneratedOTP(OTPParam parm);
        Task<string> CompareOTP(OTPParam parm);
        Task<string> DeactivateStaffFaterOTPVerification(string phoneNumber, string otp);
        Task<int> UpdateThirdPartIdOnBranch(int thirdPartyId, int branchId);
        Task<IEnumerable<ThirdPartyBillingUserParam>> GetBranchUserForPaymentThirdPartyIntegration();
        Task<IEnumerable<BranchIdParam>> GetBranchDetailsForBillGeneration();
        Task<ThirdPartySellerRegistrationParam> GetBranchAndUserDetailsForSellerRegistration(int branchId);
        Task<ThirdPartyUserRegisterParam> GetUserDetailsForUserRegistrationForSeller(UserIDParam branchIdParam);
        Task<string> InsertIntoServicenearBill(ServicenearBillParam parm);
        Task<string> UpdatePaymentStatusOfBill(int id);
        Task<int> UpdateSalesPOSSettingsForBranch(string salesPosSettings, int branchId,string whatsappSettings);
        Task<int> UpdateSalesPOSUserIdForBranch(int salesPosId, int userId);
        Task<ServicenearPostModel> GetStaffIdAndBranchIdForSalesPOS(ServiceNearIdGetParams serviceNearIdGetParams);
        Task<string> GetShopIdForSalesPOS(string ShopUnique);
        Task<bool> CheckUsernameAndPasswordExist(string userName, string password);
        Task<int> UpdateSalesPOSUserIdForShop(int salesPosId, int shopId);
        Task<IEnumerable<InsertShop>> GetAllShopsOfBranch(int branchId);

     
    }
}
