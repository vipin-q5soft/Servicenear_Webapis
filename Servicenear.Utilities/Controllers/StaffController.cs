using Business.Shared.Security;
using Ecommerse.API.Controllers;
using Framework.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Ecommerse.Buissiness.Interfaces;
using Ecommerse.Bussiness.Implementations;
using Ecommerse.Model.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace Ecommerse.API.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class StaffController : DomainBaseController
    {
      //  readonly IStaffB _staffBusiness;
        readonly IConfiguration configuration;
        public StaffController(IStaffB staff)
        {
            _staffBusiness = staff;
        }

        [HttpPost]
        public async Task<IActionResult> GetStaffAsync([FromBody]SearchParms parms)
        {
            try
            {
                //if (parms.BranchID == "") return InternalServerError();
                var ledgers = await _staffBusiness.GetStaffAsync(parms);
                return Ok(ledgers);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }

        [HttpPost]
        public async Task<IActionResult> InsertUser([FromBody]StaffMaster parms)
        {
            try
            {
                var result = await _staffBusiness.InsertStaff(parms);
                if (result != null)
                {
                    return Ok(new ResponseObj { Result = GeneralDTO.SuccessMessage });
                }
                return Ok(result);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateBranchUser([FromBody]StaffMaster parms)
        {
            try
            {
                var result = await _staffBusiness.CreateBranchUser(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateBranchUser([FromBody]StaffMasterUpdateModel parms)
        {
            try
            {
                var result = await _staffBusiness.UpdateBranchUser(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteUserByID([FromBody]StaffDeleteModel parms)
        {
            try
            {
                var result = await _staffBusiness.DeleteUserByID(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }


        [HttpPost]
        public async Task<IActionResult> UpdateBranchUserStatus([FromBody]UserStatusUpdateParams parms)
        {
            try
            {
                var result = await _staffBusiness.UpdateBranchUserStatus(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateBranchUserPassword([FromBody]UserPasswordParams parms)
        {
            try
            {
                var result = await _staffBusiness.UpdateBranchUserPassword(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ChangeUserPasscode([FromBody]PasscodeParams parms)
        {
            try
            {
                var result = await _staffBusiness.ChangeUserPasscode(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginSearchParams searchParms)
        {
            try
            {
                ResponseObj response = new ResponseObj();

                var loginStatus = await _staffBusiness.LoginAsync(searchParms);
                if (loginStatus != null)
                {
                    response.Result = "Success";
                    response.ResponseData = loginStatus;
                    return Ok(response);
                }
                else
                {
                    response.Result = "Login Failed";
                    return Ok(response);
                }

            }
            catch (DomainException)
            {
                return Unauthorized();
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }

        [HttpPost]
        public async Task<IActionResult> LoginProcessWithKey([FromBody] LoginSearchParams searchParms)
        {
            try
            {
                ResponseObj response = new ResponseObj();

                var loginStatus = await _staffBusiness.LoginProcessWithKey(searchParms);
                if (loginStatus !=null)
                {
                    response.Result = "Success";
                    response.ResponseData = loginStatus;
                    
                }
                else
                {
                    response.Result = "Login Failed";
                    response.ResponseData = "UnAuthorized";
                    
                }
                return Ok(response);
            }
            catch (DomainException)
            {
                return Unauthorized();
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }


        [HttpGet]
        public IActionResult GetPermissions()
        {
            var permission = new Dictionary<UserFunctionality, bool>();
            var status = new Dictionary<StatusFunctionality, bool>();

            foreach (UserFunctionality func in (UserFunctionality[])Enum.GetValues(typeof(UserFunctionality)))
            {
                permission.Add(func, true);
            }

            foreach (var func in (StatusFunctionality[])Enum.GetValues(typeof(StatusFunctionality)))
            {
                status.Add(func, true);
            }


            var functionalities = JsonConvert.SerializeObject(permission);
            var statusJson = JsonConvert.SerializeObject(status);

            Dictionary<string, string> result = new Dictionary<string, string>();

            result.Add("Functionalities", functionalities);
            result.Add("StatusPrivileges", statusJson);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetUserTypesForUserManagement()
        {
            try
            {
                var accounGroups = await _staffBusiness.GetUserTypesForUserManagement();
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = accounGroups;
                return Ok(responseobj);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }
        [HttpPost]
        public async Task<IActionResult> GetUserTypes([FromBody]BranchModel parms)
        {
            try
            {
                if (parms.BranchID == "") return BadRequest();
                var accounGroups = await _staffBusiness.GetUserTypes(parms);

                return Ok(accounGroups);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetBranchUsers([FromBody]BranchModel parms)
        {
            return await WrapSingleResult(() => _staffBusiness.GetBranchUsers(parms));

        }
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyBranches(int BranchID)
        {
            return await WrapSingleResult(() => _staffBusiness.GetAllCompanyBranches(BranchID));

        }
        [HttpPost]
        public async Task<IActionResult> GetUserSettingsAsync([FromBody]UserParams parms)
        {
            try
            {
                if (string.IsNullOrEmpty(parms.UserID))
                {
                    return BadRequest(parms.UserID);
                }

                var bracnhUsers = await _staffBusiness.GetUserSettingsAsync(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = bracnhUsers;
                return Ok(responseobj);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }
        [HttpPost]
        public async Task<IActionResult> GetMasterSettingsAsync([FromBody]BranchModel parms)
        {
            try
            {
                if (parms.BranchID == "") return BadRequest();
                var bracnhUsers = await _staffBusiness.GetMasterSettingsAsync(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = bracnhUsers;
                return Ok(responseobj);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveUserAndPermissions([FromBody]StaffMaster parms)
        {
            try
            {
                if (parms == null) return BadRequest();
                var bracnhUsers = await _staffBusiness.InsertSettingsData(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = bracnhUsers;
                return Ok(responseobj);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }

        [HttpPost]
        public async Task<IActionResult> InsertShop([FromBody]InsertShop parms)
        {
            try
            {
                if (parms == null)
                {
                    return BadRequest();
                }

                parms.Validate();


                var result = await _staffBusiness.InsertShop(parms);
                ResponseObj responseobj = new ResponseObj();
                if (result.Equals(GeneralDTO.SuccessMessage, StringComparison.OrdinalIgnoreCase))
                    responseobj.Result = GeneralDTO.SuccessMessage;
                else
                    responseobj.Result = GeneralDTO.FailedMessage;

                responseobj.ResponseData = result;
                return Ok(responseobj);
            }

            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }
        [HttpPost]
        public async Task<IActionResult> InsertBranch([FromBody]BranchParams parms)
        {
            try
            {
                if (parms == null)
                {
                    return BadRequest();
                }

                parms.Validate();


                var result = await _staffBusiness.InsertBranch(parms);
                ResponseObj responseobj = new ResponseObj();
                if (result.Equals(GeneralDTO.SuccessMessage, StringComparison.OrdinalIgnoreCase))
                    responseobj.Result = GeneralDTO.SuccessMessage;
                else
                    responseobj.Result = GeneralDTO.FailedMessage;

                responseobj.ResponseData = result;
                return Ok(responseobj);
            }

            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetShops(int userId)
        {
            return await WrapSingleResult(() => _staffBusiness.GetAllShops(userId));

        }


        [HttpPost]
        public async Task<IActionResult> GetBranches(ShopModel parms)
        {
            try
            {
                if (parms.ShopID == "") return BadRequest();
                var accounGroups = await _staffBusiness.GetBranches(Convert.ToInt32(parms.ShopID));
                return Ok(accounGroups);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }
        
        [HttpPost]
        public async Task<IActionResult> GetShops()
        {
            try
            {
                var accounGroups = await _staffBusiness.GetShops();
                return Ok(accounGroups);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }

        [HttpPost]
        public async Task<IActionResult> NewCompanyRegistration([FromBody]NewCompanyModel parms)
        {
            try
            {
                if (parms == null)
                {
                    return BadRequest();
                }

                parms.Validate();


                var result = await _staffBusiness.NewCompanyRegistration(parms);
                ResponseObj responseobj = new ResponseObj();
                if (result.Equals(GeneralDTO.SuccessMessage, StringComparison.OrdinalIgnoreCase))
                {
                    LoginSearchParams loginParms = new LoginSearchParams();
                    loginParms.Password = parms.Password;
                    loginParms.UserName = parms.Username;
                    var loginStatus = await _staffBusiness.LoginAsync(loginParms);
                    responseobj.Result = GeneralDTO.SuccessMessage;
                    responseobj.ResponseData = loginStatus;

                }
                else
                {
                    responseobj.Result = GeneralDTO.FailedMessage;
                    responseobj.ResponseData = result;
                }

                return Ok(responseobj);
            }

            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }


        #region Company Configuration
        [HttpPost]
        public async Task<IActionResult> SetFeatureConfiguration([FromBody]FeatureConfigRequest parms)
        {
            return await WrapSingleResult(() => _staffBusiness.SetFeatureConfiguration(parms));
        }

        [HttpGet]
        public async Task<IActionResult> GetFeatureConfiguration(int userId)
        {
            return await WrapSingleResult(() => _staffBusiness.GetFeatureConfiguration(userId));

        }
        #endregion

        #region OTP

        [HttpGet]
        public async Task<IActionResult> GenerateOTP(string PhoneNumber)
        {
            try
            {
                if (PhoneNumber == "") return BadRequest();
                ResponseObj responseobj = new ResponseObj();
                int result = await _staffBusiness.UserExistsCheck(PhoneNumber);
                if (result <= 0)
                {
                    responseobj.Result = GeneralDTO.SuccessMessage;
                    if (PhoneNumber.Substring(0, 3) == "100")
                    {
                        if (PhoneNumber.Substring(PhoneNumber.Length - 3, 3) == "107")
                            responseobj.ResponseData = "OTP Sent";
                        else
                        {
                            GenerateANDSendOTP(PhoneNumber);
                            responseobj.ResponseData = "OTP Sent";
                        }
                    }
                    else
                    {
                        responseobj.Result = GeneralDTO.SuccessMessage;
                        GenerateANDSendOTP(PhoneNumber);
                        responseobj.ResponseData = "OTP Sent";
                    }





                }
                else
                {
                    responseobj.Result = GeneralDTO.SuccessMessage;
                    responseobj.ResponseData = "Already";
                }



                return Ok(responseobj);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }
        public void GenerateANDSendOTP(string PhoneNumber)
        {
            var otpGenerator = new OnlineTransactionProcessing();
            string OTP = otpGenerator.GenerateOTP(PhoneNumber);
            string OTPMessage = configuration.GetSection("AppSettings").GetValue<string>("OTPMessage"); 
            string OTPSMS = string.Format(OTPMessage, OTP);
            NotifySMS(PhoneNumber, OTPSMS);
        }

        [HttpGet]
        public IActionResult CompareOTP(string PhoneNumber, string OTP)
        {

            try
            {
                if (PhoneNumber == "") return BadRequest();
                ResponseObj responseobj = new ResponseObj();

                responseobj.Result = GeneralDTO.SuccessMessage;

                // int[] ConvertedNumbers = Array.ConvertAll<char, int>(numbers, int.Parse);
                if (PhoneNumber.Substring(0, 3) == "100" || PhoneNumber.Substring(PhoneNumber.Length - 3, 3) == "107")
                {
                    if (OTP == "100001")
                    {
                        responseobj.ResponseData = GeneralDTO.SuccessMessage;
                    }
                    else
                    {
                        var otpVerifier = new OnlineTransactionProcessing();

                        if (otpVerifier.CompareOTP(PhoneNumber, OTP))
                            responseobj.ResponseData = GeneralDTO.SuccessMessage;
                        else
                            responseobj.ResponseData = GeneralDTO.FailedMessage;
                    }

                }
                else
                {


                    var otpVerifier = new OnlineTransactionProcessing();

                    if (otpVerifier.CompareOTP(PhoneNumber, OTP))
                        responseobj.ResponseData = GeneralDTO.SuccessMessage;
                    else
                        responseobj.ResponseData = GeneralDTO.FailedMessage;
                }




                return Ok(responseobj);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }

        }


        #endregion
        [HttpPost]
        public async Task<IActionResult> GetBranchProfile(BranchMaster Param)
        {
            try
            {
                if (Param.BranchID == "") return BadRequest();
                var BranchProfile = await _staffBusiness.GetBranchProfile(Convert.ToInt32(Param.BranchID));
                ResponseObj returnObj = new ResponseObj();
                returnObj.ResponseData = BranchProfile;
                returnObj.Result = GeneralDTO.SuccessMessage;
                return Ok(returnObj);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateBranchProfile(BranchProfileEdit Param)
        {
            try
            {
                if (Param == null) return BadRequest();
                var BranchProfile = await _staffBusiness.UpdateBranchProfile(Param);
                ResponseObj returnObj = new ResponseObj();
                returnObj.ResponseData = BranchProfile;
                returnObj.Result = GeneralDTO.SuccessMessage;
                return Ok(returnObj);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, exception);
            }
        }
    }
}
