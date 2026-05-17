
using Ecommerse.ModelCore.Models;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Implementations
{
    public class StaffB : IStaffB
    {
        readonly IStaffRepository _staffRepo;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        public StaffB(IStaffRepository staffRepository)
        {
            _staffRepo = staffRepository;
        }
        public Task<BranchIdAndUserIdDataModel> getBranchIdByUserNameAndPassword(string userName, string password)
        {
            return _staffRepo.getBranchIdByUserNameAndPassword(userName, password);
        }
        public Task<CurrentUser> LoginAsync(LoginSearchParams parms, string LastUpdateDate)
        {
            return _staffRepo.LoginAsync(parms, LastUpdateDate);

        }
        public Task<CurrentUser> LoginProcessWithKey(LoginSearchParams parms, string LastUpdateDate)
        {
            return _staffRepo.LoginProcessWithKey(parms, LastUpdateDate);

        }
        public Task<IEnumerable<StaffModel>> GetStaffAsync(SearchParms parms)
        {
            return _staffRepo.GetStaffAsync(parms);
        }
        public Task<IEnumerable<UserTypes>> GetUserTypes(BranchModel branch)
        {
            return _staffRepo.GetUserTypes(branch);
        }
        public Task<IEnumerable<UserTypes>> GetUserTypesForUserManagement()
        {
            return _staffRepo.GetUserTypesForUserManagement();
        }
        public Task<IEnumerable<BranchUserModel>> GetBranchUsers(BranchModel branch)
        {
            return _staffRepo.GetBranchUsers(branch);

        }
        public Task<IEnumerable<UserIdIntegrationModel>> GetBranchUsersForIntegration(int branchId)
        {
            return _staffRepo.GetBranchUsersForIntegration(branchId);

        }
        //public Task<IEnumerable<TobeOnlineUserParam>> GetBranchUsersForTobeOnlineIntegration(int branchId)
        //{
        //    return _staffRepo.GetBranchUsersForTobeOnlineIntegration(branchId);
        //}

        public Task<ThirdPartySellerRegistrationParam> GetBranchDataForTobeOnlineIntegration(int branchId)
        {
            return _staffRepo.GetBranchDataForTobeOnlineIntegration(branchId);
        }
        public Task<IEnumerable<string>> InsertStaff(StaffMaster staff)
        {
            return _staffRepo.InsertStaff(staff);
        }

        public Task<string> CreateBranchUser(StaffMaster staff)
        {
            return _staffRepo.CreateBranchUser(staff);
        }
        public Task<string> UpdateBranchUser(StaffMasterUpdateModel staff)
        {
            return _staffRepo.UpdateBranchUser(staff);
        }

        public Task<string> DeleteUserByID(StaffDeleteModel staff)
        {
            return _staffRepo.DeleteUserByID(staff);
        }
        public Task<string> UpdateBranchUserStatus(UserStatusUpdateParams staff)
        {
            return _staffRepo.UpdateBranchUserStatus(staff);
        }
        public Task<string> UpdateBranchUserPassword(UserPasswordParams staff)
        {
            return _staffRepo.UpdateBranchUserPassword(staff);
        }
        public Task<string> ChangeUserPasscode(PasscodeParams staff)
        {
            return _staffRepo.ChangeUserPasscode(staff);
        }
        public Task<IEnumerable<SettingsModel>> GetMasterSettingsAsync(BranchModel Shop)
        {
            return _staffRepo.GetMasterSettingsAsync(Shop);
        }
        public Task<StaffSettingsModel> GetUserSettingsAsync(UserParams user)
        {
            return _staffRepo.GetUserSettingsAsync(user);
        }

        public Task<string> InsertSettingsData(StaffMaster parm)
        {
            return _staffRepo.InsertSettingsData(parm);
        }
        public Task<string> InsertSettingsDataForSalesPOS(StaffMaster parm)
        {
            return _staffRepo.InsertSettingsDataForSalesPOS(parm);
        }
        public Task<string> DeleteShop(BranchIdParam parm)
        {
            return _staffRepo.DeleteShop(parm);
        }
        public Task<string> InsertShop(InsertShop parm)
        {
            return _staffRepo.InsertShop(parm);
        }
        public Task<string> InsertShopForPOS(InsertShop parm)
        {
            return _staffRepo.InsertShopForPOS(parm);
        }
        public Task<string> InsertVendor(InsertShop parm)
        {
            return _staffRepo.InsertVendor(parm);
        }
        public Task<string> InsertBranch(BranchParams parm)
        {
            return _staffRepo.InsertBranch(parm);
        }
        public Task<string> NewCompanyRegistration(NewCompanyModel parm)
        {
            return _staffRepo.NewCompanyRegistration(parm);
        }
        public Task<IEnumerable<BranchMaster>> GetBranches(int ShopID)
        {
            return _staffRepo.GetBranches(ShopID);
        }
        public Task<IEnumerable<BranchMasterModel>> GetAllCompanyBranches(int BranchID)
        {
            return _staffRepo.GetAllCompanyBranches(BranchID);
        }
        public Task<IEnumerable<ShopMaster>> GetShops()
        {
            return _staffRepo.GetShops();
        }

        public Task<IEnumerable<InsertShop>> GetAllShops(int userId)
        {
            return _staffRepo.GetAllUserShops(userId);
        }
        public Task<IEnumerable<InsertShop>> GetAllShopsOfBranch(int branchId)
        {
            return _staffRepo.GetAllShopsOfBranch(branchId);
        }
        public Task<IEnumerable<InsertShop>> GetAllVendorsForDistribution(int userId)
        {
            return _staffRepo.GetAllVendorsForDistribution(userId);
        }
        public Task<int> UserExistsCheck(string PhoneNumber)
        {
            return _staffRepo.UserExistsCheck(PhoneNumber);
        }

        public Task<string> SetFeatureConfiguration(FeatureConfigRequest request)
        {
            request.Validate();
            return _staffRepo.SetFeatureConfiguration(request);
        }

        public Task<string> GetFeatureConfiguration(int userId)
        {
            return _staffRepo.GetFeatureConfiguration(userId);
        }
        public Task<BranchProfileModel> GetBranchProfile(int BranchID)
        {
            return _staffRepo.GetBranchProfile(BranchID);
        }
        public Task<string> UpdateBranchProfile(BranchProfileEdit BranchID)
        {
            return _staffRepo.UpdateBranchProfile(BranchID);
        }
        public Task<string> SaveGeneratedOTP(OTPParam parm)
        {
            return _staffRepo.SaveGeneratedOTP(parm);
        }
        public Task<string> CompareOTP(OTPParam parm)
        {
            return _staffRepo.CompareOTP(parm);
        }
        public Task<string> DeactivateStaffFaterOTPVerification(string phoneNumber, string otp)
        {
            return _staffRepo.DeactivateStaffFaterOTPVerification(phoneNumber, otp);
        }
        public Task<int> UpdateThirdPartIdOnBranch(int thirdPartyId, int branchId)
        {
            return _staffRepo.UpdateThirdPartIdOnBranch(thirdPartyId, branchId);

        }
        public Task<IEnumerable<ThirdPartyBillingUserParam>> GetBranchUserForPaymentThirdPartyIntegration()
        {
            return _staffRepo.GetBranchUserForPaymentThirdPartyIntegration();
        }
        public Task<IEnumerable<BranchIdParam>> GetBranchDetailsForBillGeneration()
        {
            return _staffRepo.GetBranchDetailsForBillGeneration();
        }
        public Task<ThirdPartySellerRegistrationParam> GetBranchAndUserDetailsForSellerRegistration(int branchId)
        {
            return _staffRepo.GetBranchAndUserDetailsForSellerRegistration(branchId);
        }


        public Task<ThirdPartyUserRegisterParam> GetUserDetailsForUserRegistrationForSeller(UserIDParam branchIdParam)
        {
            return _staffRepo.GetUserDetailsForUserRegistrationForSeller(branchIdParam);
        }
        public Task<string> InsertIntoServicenearBill(ServicenearBillParam parm)
        {
            return _staffRepo.InsertIntoServicenearBill(parm);
        }

        public Task<string> UpdatePaymentStatusOfBill(int id)
        {
            return _staffRepo.UpdatePaymentStatusOfBill(id);
        }

        public Task<int> UpdateSalesPOSSettingsForBranch(string salesPosSettings, int branchId, string whatsappSettings)
        {
            return _staffRepo.UpdateSalesPOSSettingsForBranch(salesPosSettings, branchId, whatsappSettings);
        }
        public Task<int> UpdateSalesPOSUserIdForBranch(int salesPosId, int userId)
        {
            return _staffRepo.UpdateSalesPOSUserIdForBranch(salesPosId, userId);
        }

        public Task<ServicenearPostModel> GetStaffIdAndBranchIdForSalesPOS(ServiceNearIdGetParams serviceNearIdGetParams)
        {
            return _staffRepo.GetStaffIdAndBranchIdForSalesPOS(serviceNearIdGetParams);
        }
        public Task<string> GetShopIdForSalesPOS(string ShopUnique)
        {
            return _staffRepo.GetShopIdForSalesPOS(ShopUnique);
        }

        public Task<bool> CheckUsernameAndPasswordExist(string userName, string password)
        {
            return _staffRepo.CheckUsernameAndPasswordExist(userName, password);
        }

        public Task<int> UpdateSalesPOSUserIdForShop(int salesPosId, int shopId)
        {
            return _staffRepo.UpdateSalesPOSUserIdForShop(salesPosId, shopId);
        }

     

    }
}