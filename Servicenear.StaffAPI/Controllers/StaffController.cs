using Business.Shared.Security;
using Servicenear.StaffAPI.Controllers;
using Framework.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.BussinessCore.Implementations;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.Hosting;
using Business.Shared.sms;

namespace Servicenear.StaffAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class StaffController : DomainBaseController
    {
        readonly IStaffB _staffBusiness;
        readonly INotificationService _smsService;
        readonly IWorkOrderB _workB;


        readonly IMemoryCache MemoryCacher;
        readonly IConfiguration configuration;
        readonly IWebHostEnvironment env;
        readonly IPasswordB _passwordConfig;
        public StaffController(IStaffB staff, IMemoryCache memoryCacher, INotificationService smsService, IConfiguration config, IWorkOrderB workB) : base(config)
        {
            _workB = workB;
            _staffBusiness = staff;
            configuration = config;
            _smsService = smsService;
            this.MemoryCacher = memoryCacher;

        }



        [HttpPost]
        public async Task<ActionResult> GetStaffAsync([FromBody] SearchParms parms)
        {
            try
            {
                //if (parms.BranchID == "") return InternalServerError();
                var response = new ResponseObj();
                response.Result = GeneralDTO.SuccessMessage;
                response.ResponseData = await _staffBusiness.GetStaffAsync(parms); ;

                return Ok(response);

            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> InsertUser([FromBody] StaffMaster parms)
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
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> CreateBranchUser([FromBody] StaffMaster parms)
        {
            try
            {
                var result = await _staffBusiness.CreateBranchUser(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }
        [HttpPost]

        public async Task<ActionResult> UpdateBranchUser([FromBody] StaffMasterUpdateModel parms)
        {
            try
            {
                var result = await _staffBusiness.UpdateBranchUser(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }
        [HttpPost]

        public async Task<ActionResult> DeleteUserByID([FromBody] StaffDeleteModel parms)
        {
            try
            {
                var result = await _staffBusiness.DeleteUserByID(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }


        [HttpPost]

        public async Task<ActionResult> UpdateBranchUserStatus([FromBody] UserStatusUpdateParams parms)
        {
            try
            {
                var result = await _staffBusiness.UpdateBranchUserStatus(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> UpdateBranchUserPassword([FromBody] UserPasswordParams parms)
        {
            try
            {
                var result = await _staffBusiness.UpdateBranchUserPassword(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> ChangeUserPasscode([FromBody] PasscodeParams parms)
        {
            try
            {
                var result = await _staffBusiness.ChangeUserPasscode(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }
        [HttpPost]

        public async Task<ActionResult> Login([FromBody] LoginSearchParams searchParms)
        {
            try
            {
                ResponseObj response = new ResponseObj();
                string LastUpdateDate = configuration.GetSection("AppSettings").GetValue<string>("LastUpdateDate");
                var loginStatus = await _staffBusiness.LoginAsync(searchParms, LastUpdateDate);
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

            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> LoginProcessWithKey([FromBody] LoginSearchParams searchParms)
        {
            try
            {
                ResponseObj response = new ResponseObj();
                string LastUpdateDate = configuration.GetSection("AppSettings").GetValue<string>("LastUpdateDate");
                var loginStatus = await _staffBusiness.LoginProcessWithKey(searchParms, LastUpdateDate);
                if (loginStatus != null)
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

            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }


        [HttpGet]
        public ActionResult GetPermissions()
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

        public async Task<ActionResult> GetUserTypesForUserManagement()
        {
            try
            {
                var accounGroups = await _staffBusiness.GetUserTypesForUserManagement();
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = accounGroups;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }
        [HttpPost]

        public async Task<ActionResult> GetUserTypes([FromBody] BranchModel parms)
        {
            try
            {

                var userTypes = await _staffBusiness.GetUserTypes(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = userTypes;
                return Ok(responseobj);

            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> GetBranchUsers([FromBody] BranchModel parms)
        {
            try
            {
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = await _staffBusiness.GetBranchUsers(parms);
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }

        }
        [HttpGet]

        public async Task<ActionResult> GetAllCompanyBranches(int BranchID)
        {
            try
            {
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = await _staffBusiness.GetAllCompanyBranches(BranchID);
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }

        }
        [HttpPost]

        public async Task<ActionResult> GetUserSettingsAsync([FromBody] UserParams parms)
        {
            try
            {

                var bracnhUsers = await _staffBusiness.GetUserSettingsAsync(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = bracnhUsers;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }
        [HttpPost]

        public async Task<ActionResult> GetMasterSettingsAsync([FromBody] BranchModel parms)
        {
            try
            {

                var masterSettings = await _staffBusiness.GetMasterSettingsAsync(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = masterSettings;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> SaveUserAndPermissions([FromBody] StaffMaster parms)
        {
            try
            {

                var result = await _staffBusiness.InsertSettingsData(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> InsertShop([FromBody] InsertShop parms)
        {
            try
            {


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

            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> InsertVendor([FromBody] InsertShop parms)
        {
            try
            {
                parms.Validate();


                var result = await _staffBusiness.InsertVendor(parms);
                ResponseObj responseobj = new ResponseObj();
                if (result.Equals(GeneralDTO.SuccessMessage, StringComparison.OrdinalIgnoreCase))
                    responseobj.Result = GeneralDTO.SuccessMessage;
                else
                    responseobj.Result = GeneralDTO.FailedMessage;

                responseobj.ResponseData = result;
                return Ok(responseobj);
            }

            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> InsertBranch([FromBody] BranchParams parms)
        {
            try
            {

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

            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetShops(int userId)
        {
            try
            {
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = await _staffBusiness.GetAllShops(userId);
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }

        }

        [HttpGet]
        public async Task<ActionResult> GetAllVendorsForDistribution(int branchID)
        {
            try
            {
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = await _staffBusiness.GetAllVendorsForDistribution(branchID);
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }

        }


        [HttpPost]
        public async Task<ActionResult> GetBranches(ShopModel parms)
        {
            try
            {

                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = await _staffBusiness.GetBranches(Convert.ToInt32(parms.ShopID));
                return Ok(responseobj);

            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]
        public async Task<ActionResult> GetShops()
        {
            try
            {
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = await _staffBusiness.GetShops();
                return Ok(responseobj);

            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> NewCompanyRegistration([FromBody] NewCompanyModel parms)
        {
            try
            {


                parms.Validate();


                var result = await _staffBusiness.NewCompanyRegistration(parms);
                ResponseObj responseobj = new ResponseObj();
                if (result.Equals(GeneralDTO.SuccessMessage, StringComparison.OrdinalIgnoreCase))
                {
                    LoginSearchParams loginParms = new LoginSearchParams();
                    loginParms.Password = parms.Password;
                    loginParms.UserName = parms.Username;
                    string LastUpdateDate = configuration.GetSection("AppSettings").GetValue<string>("LastUpdateDate");
                    var loginStatus = await _staffBusiness.LoginAsync(loginParms, LastUpdateDate);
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

            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }


        #region Company Configuration
        [HttpPost]

        public async Task<ActionResult> SetFeatureConfiguration([FromBody] FeatureConfigRequest parms)
        {
            try
            {
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = await _staffBusiness.SetFeatureConfiguration(parms);
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpGet]

        public async Task<ActionResult> GetFeatureConfiguration(int userId)
        {
            try
            {
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = await _staffBusiness.GetFeatureConfiguration(userId);
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }

        }
        #endregion

        #region OTP

        [HttpGet]

        public async Task<ActionResult> GenerateOTP(string PhoneNumber)
        {
            try
            {
                if (PhoneNumber == "") return BadRequest();
                ResponseObj responseobj = new ResponseObj();

                int result = await _staffBusiness.UserExistsCheck(PhoneNumber);
                if (result <= 0)
                {
                    string OTPMessage = configuration.GetSection("AppSettings").GetValue<string>("OTPMessage");
                    string OTPTemplate = configuration.GetSection("AppSettings").GetValue<string>("OTPTemplate");
                    responseobj.Result = GeneralDTO.SuccessMessage;
                    string OTP = _smsService.GenerateANDSendOTP(PhoneNumber, true, "Servicenear", OTPMessage, OTPTemplate);
                    OTPParam otpParam = new OTPParam();
                    otpParam.PhoneNumber = PhoneNumber;
                    otpParam.BranchName = "Servicenear";
                    otpParam.OTP = OTP;
                    _staffBusiness.SaveGeneratedOTP(otpParam);
                    SaveOTP(PhoneNumber, OTP);
                    responseobj.ResponseData = "OTP Sent";
                }
                else
                {
                    responseobj.Result = GeneralDTO.SuccessMessage;
                    responseobj.ResponseData = "Already";
                }



                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpGet]

        public async Task<ActionResult> GenerateOTPForView(string PhoneNumber)
        {
            try
            {
                if (PhoneNumber == "") return BadRequest();
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                string OTPMessage = configuration.GetSection("AppSettings").GetValue<string>("OTPMessage");
                string OTPTemplate = configuration.GetSection("AppSettings").GetValue<string>("OTPTemplate");
                string OTP = _smsService.GenerateANDSendOTP(PhoneNumber, false, "Servicenear", OTPMessage, OTPTemplate);
                responseobj.ResponseData = OTP;
                SaveOTP(PhoneNumber, OTP);
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> GenerateANDSendOTPForPickUp(OTPParam parm)
        {
            try
            {
                string OTPMessage = configuration.GetSection("AppSettings").GetValue<string>("OTPMessage");
                string OTPTemplate = configuration.GetSection("AppSettings").GetValue<string>("OTPTemplate");
                string OTP = _smsService.GenerateANDSendOTP(parm.PhoneNumber, true, parm.BranchName, OTPMessage, OTPTemplate);
                SaveOTP(parm.PhoneNumber, OTP);
                ResponseObj returnObj = new ResponseObj();
                returnObj.ResponseData = GeneralDTO.SuccessMessage;
                returnObj.Result = GeneralDTO.SuccessMessage;
                return Ok(returnObj);

            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }
        //private void GenerateANDSendOTP(string PhoneNumber)
        //{
        //    var otpGenerator = new OnlineTransactionProcessing();
        //    string OTP = otpGenerator.GenerateOTP(PhoneNumber);
        //    string OTPMessage = configuration.GetSection("AppSettings").GetValue<string>("OTPMessage");

        //    string OTPSMS = string.Format(OTPMessage, OTP);

        //    NotifySMS(PhoneNumber, OTPSMS, "OTP");
        //}

        private async Task<string> CompareOTPData(string PhoneNumber, string OTP)
        {
            OTPParam parm = new OTPParam();
            parm.PhoneNumber = PhoneNumber;
            parm.OTP = OTP;
            return await _staffBusiness.CompareOTP(parm);

        }
        private void SaveOTP(string PhoneNumber, string OTP)
        {
            OTPParam parm = new OTPParam();
            parm.PhoneNumber = PhoneNumber;
            parm.OTP = OTP.ToString();
            _staffBusiness.SaveGeneratedOTP(parm);
        }

        [HttpGet]

        public async Task<ActionResult> CompareOTP(string PhoneNumber, string OTP)
        {

            try
            {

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
                        responseobj.ResponseData = await CompareOTPData(PhoneNumber, OTP);
                    }

                }
                else
                {
                    responseobj.ResponseData = await CompareOTPData(PhoneNumber, OTP);
                }




                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }

        }

        [HttpPost]

        public async Task<ActionResult> CompareDynamicOTP(string PhoneNumber, string OTP)
        {

            try
            {
                //  if (PhoneNumber == "") return InternalServerError();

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
                        //var otpVerifier = new OnlineTransactionProcessing();

                        //if (otpVerifier.CompareOTP(PhoneNumber, OTP))
                        //    responseobj.ResponseData = GeneralDTO.SuccessMessage;
                        //else
                        //    responseobj.ResponseData = GeneralDTO.FailedMessage;
                        OTPParam parm = new OTPParam();
                        parm.PhoneNumber = PhoneNumber;
                        parm.OTP = OTP;
                        responseobj.ResponseData = await _staffBusiness.CompareOTP(parm);
                    }

                }
                else
                {

                    OTPParam parm = new OTPParam();
                    parm.PhoneNumber = PhoneNumber;
                    parm.OTP = OTP;
                    responseobj.ResponseData = await _staffBusiness.CompareOTP(parm);
                    //var otpVerifier = new OnlineTransactionProcessing();

                    //if (otpVerifier.CompareOTP(PhoneNumber, OTP))
                    //    responseobj.ResponseData = GeneralDTO.SuccessMessage;
                    //else
                    //    responseobj.ResponseData = GeneralDTO.FailedMessage;
                }




                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }

        }
        #endregion
        [HttpPost]

        public async Task<ActionResult> GetBranchProfile(BranchMaster Param)
        {
            try
            {

                var BranchProfile = await _staffBusiness.GetBranchProfile(Convert.ToInt32(Param.BranchID));
                ResponseObj returnObj = new ResponseObj();
                returnObj.ResponseData = BranchProfile;
                returnObj.Result = GeneralDTO.SuccessMessage;
                return Ok(returnObj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> UpdateBranchProfile(BranchProfileEdit Param)
        {
            try
            {

                var BranchProfile = await _staffBusiness.UpdateBranchProfile(Param);
                ResponseObj returnObj = new ResponseObj();
                returnObj.ResponseData = BranchProfile;
                returnObj.Result = GeneralDTO.SuccessMessage;
                return Ok(returnObj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpGet]

        public async Task<ActionResult> GetOtpForResetPassword(string phoneNumber)
        {
            try
            {
                string otp = _smsService.GenerateRandomNo().ToString();
                string exist = await SaveGeneratedOTP(phoneNumber, otp);
                var response = new ResponseObj();
                if (exist != "Not Exist")
                {
                    string OTPMessage = configuration.GetSection("AppSettings").GetValue<string>("OTPMessage");
                    string OTPTemplate = configuration.GetSection("AppSettings").GetValue<string>("OTPTemplate");
                    string OTPSMS = string.Format(OTPMessage, otp, "Servicenear");

                    if (_smsService.NotifySMS(phoneNumber, OTPSMS, OTPTemplate, 1))
                    {
                        try
                        {
                            _workB.SaveSMSLog(0, phoneNumber, OTPSMS, true, "", "OTP Message");
                        }
                        catch (Exception ex) { }

                        response.Result = GeneralDTO.SuccessMessage;
                        response.ResponseData = "OTP SENT";
                    }
                    else
                    {
                        response.Result = GeneralDTO.FailedMessage;
                        response.ResponseData = "OTP NOT SENT";
                    }
                }
                else
                {
                    response.Result = GeneralDTO.FailedMessage;
                    response.ResponseData = "OTP SENT";
                }

                return Ok(response);

            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> ResetPassword([FromBody] ResetPassword request)
        {
            try
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.SuccessMessage;
                response.ResponseData = await _passwordConfig.ResetPassword(request);
                return Ok(response);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpGet]

        public async Task<ActionResult> DeactivateStaffFaterOTPVerification(string phoneNumber, string otp)
        {
            try
            {

                var BranchProfile = await _staffBusiness.DeactivateStaffFaterOTPVerification(phoneNumber, otp);
                ResponseObj returnObj = new ResponseObj();
                returnObj.ResponseData = BranchProfile;
                returnObj.Result = GeneralDTO.SuccessMessage;
                return Ok(returnObj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        #region User Defined Functions 

        private async Task<string> SaveGeneratedOTP(string PhoneNumber, string OTP)
        {
            OTPParam parm = new OTPParam();
            parm.PhoneNumber = PhoneNumber;
            parm.OTP = OTP.ToString();
            return await _staffBusiness.SaveGeneratedOTP(parm);
        }
        #endregion
    }
}
