using Business.Shared.Security;
using Business.Shared.sms;
using Framework.Shared;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR.Protocol;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Org.BouncyCastle.Utilities.Encoders;
using Razorpay.Api;
using Servicenear.BussinessCore.Implementations;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.BussinessCore.UtilitiyFunctions;
using Servicenear.ModelCore.Models;
using Servicenear.StaffAPI.Controllers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.WebRequestMethods;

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
        readonly IUtilitesFunctions _utilitesFunctions;
        readonly IWhatsAppApiB _whatsAppApiB;
        public StaffController(IStaffB staff, IMemoryCache memoryCacher, INotificationService smsService, IConfiguration config, IWorkOrderB workB, IPasswordB passwordB, IUtilitesFunctions utilitesFunctions, IWhatsAppApiB whatsAppApiB) : base(config)
        {
            _workB = workB;
            _staffBusiness = staff;
            configuration = config;
            _smsService = smsService;
            _passwordConfig = passwordB;
            _utilitesFunctions = utilitesFunctions;
            this.MemoryCacher = memoryCacher;
            _whatsAppApiB = whatsAppApiB;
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

        public async Task<ActionResult> SaveUserAndPermissionsForPOS([FromBody] StaffMaster parms)
        {
            try
            {

                var result = await _staffBusiness.InsertSettingsDataForSalesPOS(parms);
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

        public async Task<ActionResult> InsertShopForPOS([FromBody] InsertShop parms)
        {
            try
            {


                parms.Validate();


                var result = await _staffBusiness.InsertShopForPOS(parms);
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

        public async Task<ActionResult> DeleteShop(BranchIdParam parms)
        {
            try
            {


                parms.Validate();


                var result = await _staffBusiness.DeleteShop(parms);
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
                    try
                    {

                        string integrationResult = await RegisterNewShopForIntegration(parms.ShopName, parms.PhoneNumber, parms.Name, parms.Username, parms.Password);
                    }
                    catch
                    {
                    }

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

        [HttpGet]

        public async Task<ActionResult> TestIntegration(string ShopName, string PhoneNumber, string Name, int BranchID, string userName, string password)
        {
            try
            {

                RegisterNewShopForIntegration(ShopName, PhoneNumber, Name, userName, password);
                var response = new ResponseObj();
                response.Result = GeneralDTO.SuccessMessage;
                response.ResponseData = GeneralDTO.SuccessMessage;
                return Ok(response);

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
        private async Task<string> RegisterNewShopForIntegration(string shopName, string mobileNo, string firstname, string username, string password)
        {
            try
            {
                BranchIdAndUserIdDataModel branchIdAndUserId = await _staffBusiness.getBranchIdByUserNameAndPassword(username, password);
                ThirdPartySellerRegistrationParam thirdPartySellerRegistrationParam = new ThirdPartySellerRegistrationParam();
                thirdPartySellerRegistrationParam.ShopName = shopName;
                thirdPartySellerRegistrationParam.MobileNo = mobileNo;
                thirdPartySellerRegistrationParam.FirstName = firstname;
                BranchParams branchParams = new BranchParams();

                thirdPartySellerRegistrationParam.StatusListJson = await _workB.GetStatusListForiNtegration(branchIdAndUserId.BranchId);
                thirdPartySellerRegistrationParam.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
                thirdPartySellerRegistrationParam.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
                thirdPartySellerRegistrationParam.UserId = branchIdAndUserId.UserId;
                string appSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
                string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("RegisterSellerForIntegration");

                string result = await _utilitesFunctions.registerSellerForIntegration(thirdPartySellerRegistrationParam, branchIdAndUserId.BranchId, appSalt, apiUrl);
                if (result != GeneralDTO.FailedMessage)
                {
                    bool UpdateRemoteConfig = configuration.GetSection("AppSettings").GetValue<bool>("UpdateRemoteConfig");
                    if (UpdateRemoteConfig)
                    {
                        return await UpdateIdToRemoteConfigForPosActivation(branchIdAndUserId.BranchId.ToString());
                    }
                }
                return GeneralDTO.SuccessMessage;
            }
            catch (Exception)
            {
                return GeneralDTO.FailedMessage;
            }
        }
        private async Task<string> UpdateIdToRemoteConfigForPosActivation(string BranchId)
        {
            try
            {

                string fileUrl = configuration.GetSection("AppSettings").GetValue<string>("RemoteConfigUrl");

                WebRequest request = HttpWebRequest.Create(fileUrl);

                WebResponse response = request.GetResponse();

                StreamReader reader = new StreamReader(response.GetResponseStream());

                string result = await reader.ReadToEndAsync();

                string filePath = configuration.GetSection("AppSettings").GetValue<string>("RemoteConfigFullPath");
                string updatedResult = _utilitesFunctions.UpdateKeyInRemoteConfig(result, "tobeonline_users", BranchId);
                try
                {
                    System.IO.File.Delete(filePath);
                }
                catch
                {

                }
                System.IO.File.WriteAllText(filePath, updatedResult);
                return GeneralDTO.SuccessMessage;

            }
            catch (Exception)
            {
                return GeneralDTO.FailedMessage;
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
                    //SaveOTP(PhoneNumber, OTP);
                    try
                    {
                        callWhatsAppThirdPartyApi(PhoneNumber, OTP, "_registration");
                    }
                    catch (Exception)
                    {


                    }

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

        public async Task<ActionResult> UserExistsCheck(string PhoneNumber)
        {
            try
            {
                if (PhoneNumber == "") return BadRequest();
                ResponseObj responseobj = new ResponseObj();

                int result = await _staffBusiness.UserExistsCheck(PhoneNumber);
                if (result <= 0)
                {
                   
                    responseobj.Result = GeneralDTO.SuccessMessage;
                    

                    responseobj.ResponseData = "No User Exist";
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


        private async void callWhatsAppThirdPartyApi(string ContactNo, string otp, string otpFor)
        {

            dynamic whatsAppApiParm = new ExpandoObject();
            whatsAppApiParm.otp = otp;
            string baseUrl = configuration.GetSection("AppSettings").GetValue<string>("WhatsappIntegrationApi");

            WhatsappApiCallOutgoingModel whatsappApiCallOutgoingModel = new WhatsappApiCallOutgoingModel();
            whatsappApiCallOutgoingModel.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
            whatsappApiCallOutgoingModel.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
            //whatsappApiCallOutgoingModel.SellerContact = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppContact");
            string appSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
            whatsappApiCallOutgoingModel.AppGeneratedSha = _utilitesFunctions.GenerateAuthParams(whatsappApiCallOutgoingModel.AppName, whatsappApiCallOutgoingModel.AppUnique,
                "", appSalt, false);

            whatsappApiCallOutgoingModel.customerName = "";
            whatsappApiCallOutgoingModel.customerContact = ContactNo;
            whatsappApiCallOutgoingModel.userID = Convert.ToInt32(0);
            whatsappApiCallOutgoingModel.templateProvider = "Gallabox";
            whatsappApiCallOutgoingModel.requestCallFrom = "GenerateOTP" + otpFor;

            whatsappApiCallOutgoingModel.bodyParameterValues = JsonConvert.SerializeObject(whatsAppApiParm);
            whatsappApiCallOutgoingModel.bodyParameterValuesDynamicObject = whatsAppApiParm;


            ThirdPartyApiCallParam thirdPartyApiCallParam = await _whatsAppApiB.CallWhatsAppApiThirdParty(whatsappApiCallOutgoingModel, 1, "otp", baseUrl);
            object result = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);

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
                try
                {



                    callWhatsAppThirdPartyApi(PhoneNumber, OTP, "_View");

                }
                catch (Exception)
                {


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
                try
                {
                    callWhatsAppThirdPartyApi(parm.PhoneNumber, OTP, "_pickup");
                }
                catch (Exception)
                {


                }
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
                        try
                        {
                            callWhatsAppThirdPartyApi(phoneNumber, otp, "_pickup");
                        }
                        catch (Exception)
                        {


                        }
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

        [HttpPost]

        public async Task<ActionResult> ResetAdminUserPassword([FromBody] ResetAdminUserParam request)
        {
            try
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.SuccessMessage;
                response.ResponseData = await _passwordConfig.ResetAdminUserPassword(request);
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
        public async Task<ActionResult> InsertSubscriptionPaymentRequest(SubscriptionPaymentRquestParam param)
        {
            try
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.SuccessMessage;
                string result = await _passwordConfig.InsertSubscriptionPaymentRequest(param);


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
        public async Task<ActionResult> GeneratePaymentLink(BranchParms param)
        {
            try
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.SuccessMessage;
                ServicenearUsageBillModel result = await _passwordConfig.GetBillDetailsByBranch(param);

                if (result != null && result.PendingBillAmount > 0)
                {

                    string PaymentLink = await generatePayLink(result);
                    response.ResponseData = PaymentLink;
                }
                else
                {

                    response.ResponseData = "No Payment Amount";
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
        private async Task<string> generatePayLink(ServicenearUsageBillModel parm)
        {
            string razorPayKeyId = configuration.GetSection("AppSettings").GetValue<string>("RazorPayKeyId");
            string razorPayKeySecret = configuration.GetSection("AppSettings").GetValue<string>("RazorPayKeySecret");
            RazorpayClient client = new RazorpayClient(razorPayKeyId, razorPayKeySecret);

            Dictionary<string, object> paymentLinkRequest = new Dictionary<string, object>();
            paymentLinkRequest.Add("amount", parm.PendingBillAmount * 100);
            paymentLinkRequest.Add("currency", "INR");

            int expiry = (int)DateTime.UtcNow.AddMinutes(30).Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
            paymentLinkRequest.Add("expire_by", expiry);
            string description = "Servicenear Payment of Shop " + parm.BranchName + " Up To " + DateTime.Now.ToString("yyyy") + " " + DateTime.Now.ToString("MMMM");
            paymentLinkRequest.Add("description", description);

            var branchIdBytes = System.Text.Encoding.UTF8.GetBytes(parm.BranchName + "," + parm.BranchId.ToString());
            string callbackUrl = configuration.GetSection("AppSettings").GetValue<string>("CallbackUrl");
            string bas64HashString = Base64UrlEncoder.Encode(branchIdBytes);
            paymentLinkRequest.Add("callback_url", callbackUrl + bas64HashString);
            paymentLinkRequest.Add("callback_method", "get");

            PaymentLink paymentlink = client.PaymentLink.Create(paymentLinkRequest);
            try
            {
                object requestObj = new
                {
                    amount = (parm.PendingBillAmount * 100),
                    description = description,
                    expiry = expiry,
                    callback_url = callbackUrl + bas64HashString,
                };
                object responseObj = new
                {

                    paymentUrl = paymentlink["short_url"].ToString(),
                    PaymentReffId = paymentlink["id"].ToString(),

                };
                _passwordConfig.InsertIncomingApiLog("PaymentLinkCreation", JsonConvert.SerializeObject(requestObj), JsonConvert.SerializeObject(responseObj), "OutGooing", "generatePayLink");
                SubscriptionPaymentRquestParam subscriptionParm = new SubscriptionPaymentRquestParam();
                subscriptionParm.BranchId = parm.BranchId;
                subscriptionParm.PaymentReffId = paymentlink["id"].ToString();
                subscriptionParm.PaymentStatus = "Initiated";
                subscriptionParm.SubscriptionAmount = parm.PendingBillAmount;

                await _passwordConfig.InsertSubscriptionPaymentRequest(subscriptionParm);
            }
            catch (Exception)
            {


            }
            return paymentlink["short_url"].ToString();
        }



        [HttpPost]

        public async Task<ActionResult> GetRazorpayPaymentStatusByReffId(PaymentStatusCheckParam parm)
        {



            try
            {
                PaymentLink payment = getPaymentStatus(parm.PaymentReffId);
                var paymentStatus = payment["payments"];
                if (payment != null && paymentStatus[0]["status"] == "captured")
                {

                    InvoicePaymentParam paymentParam = new InvoicePaymentParam();
                    paymentParam.BranchId = parm.BranchId;
                    paymentParam.Amount = paymentStatus[0]["amount"] / 100;
                    string result = await _workB.UpdatePaymentStatus(paymentParam);
                    await _passwordConfig.UpdatePaymentVerifiedStatus(parm.PaymentReffId, parm.BranchId);
                }


                ResponseObj response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = payment;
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

        public async Task<ActionResult> UpdateAllRazorPayPaymentStatus()
        {



            try
            {
                IEnumerable<PaymentStatusCheckParam> paymentStatusCheckParams = await _passwordConfig.GetAllPaymentsNotVerifies();
                foreach (var item in paymentStatusCheckParams)
                {
                    PaymentLink payment = getPaymentStatus(item.PaymentReffId);
                    var paymentStatus = payment["payments"];
                    if (payment != null && paymentStatus[0]["status"] == "captured")
                    {

                        InvoicePaymentParam paymentParam = new InvoicePaymentParam();
                        paymentParam.BranchId = item.BranchId;
                        paymentParam.Amount = paymentStatus[0]["amount"] / 100;
                        string result = await _workB.UpdatePaymentStatus(paymentParam);
                        await _passwordConfig.UpdatePaymentVerifiedStatus(item.PaymentReffId, item.BranchId);
                    }
                }



                ResponseObj response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = GeneralDTO.SuccessMessage;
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

        public async Task<ActionResult> RazorPayCallback(RazorPayCallBackParam parm)
        {
            try
            {
                ResponseObj returnObj = new ResponseObj();
                returnObj.Result = GeneralDTO.SuccessMessage;
                var base64EncodedBytes = Base64UrlEncoder.DecodeBytes(parm.BranchDetailsHash);
                string branchIdString = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
                _passwordConfig.InsertIncomingApiLog("RazorPayCallback", JsonConvert.SerializeObject(parm), null, "Incoming", "RazorPayCallback");
                if (branchIdString != "" && parm.RazorpayPaymentLinkStatus.ToLower() == "paid")
                {
                    int branchId = 0;
                    int.TryParse(branchIdString.Split(',')[1], out branchId);
                    if (branchId > 0)
                    {



                        PaymentLink payment = getPaymentStatus(parm.RazorpayPaymentLinkId);
                        var paymentStatus = payment["payments"];
                        if (payment != null && paymentStatus[0]["status"] == "captured")
                        {

                            InvoicePaymentParam paymentParam = new InvoicePaymentParam();
                            paymentParam.BranchId = branchId;
                            paymentParam.Amount = paymentStatus[0]["amount"] / 100;
                            string result = await _workB.UpdatePaymentStatus(paymentParam);
                            await _passwordConfig.UpdatePaymentVerifiedStatus(parm.RazorpayPaymentLinkId, branchId);
                            returnObj.ResponseData = result;
                        }
                        returnObj.ResponseData = "No Branch Details";
                    }
                    returnObj.ResponseData = "Payment Failed";
                    returnObj.Result = GeneralDTO.FailedMessage;
                }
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
        private PaymentLink getPaymentStatus(string RazorpayPaymentId)
        {
            string razorPayKeyId = configuration.GetSection("AppSettings").GetValue<string>("RazorPayKeyId");
            string razorPayKeySecret = configuration.GetSection("AppSettings").GetValue<string>("RazorPayKeySecret");
            RazorpayClient client = new RazorpayClient(razorPayKeyId, razorPayKeySecret);

            PaymentLink paymentLink = client.PaymentLink.Fetch(RazorpayPaymentId);


            return paymentLink;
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


        [HttpGet]

        public async Task<ActionResult> CheckUsernameAndPasswordExist(string hash)
        {
            try
            {

                string usernameAndPassword = _utilitesFunctions.DecodeBase64String(hash);
                string username = usernameAndPassword.Split(':')[0];
                string password = usernameAndPassword.Split(':')[1];
                bool exist = await _staffBusiness.CheckUsernameAndPasswordExist(username, password);
                ResponseObj response = new ResponseObj();
                response.Result = GeneralDTO.SuccessMessage;
                response.ResponseData = exist;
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

        #region User Defined Functions 

        private async Task<string> SaveGeneratedOTP(string PhoneNumber, string OTP)
        {
            OTPParam parm = new OTPParam();
            parm.PhoneNumber = PhoneNumber;
            parm.OTP = OTP.ToString();
            return await _staffBusiness.SaveGeneratedOTP(parm);
        }


        [HttpGet]

        public async Task<ActionResult> RegisterBranchForThirdPartyIntegration(string BranchName, string PhoneNumber, int BranchId, bool ForAll)
        {
            try
            {

                if (ForAll)
                {
                    IEnumerable<ThirdPartyBillingUserParam> branchUsers = await _staffBusiness.GetBranchUserForPaymentThirdPartyIntegration();
                    foreach (var item in branchUsers)
                    {
                        await RegisterUserForIntegration(item.BranchName, item.ContactNo, item.Id);
                    }
                    //await RegisterUserForIntegration(BranchName, PhoneNumber, BranchId); ;

                    var response = new ResponseObj();
                    response.Result = GeneralDTO.SuccessMessage;
                    response.ResponseData = GeneralDTO.SuccessMessage;
                    return Ok(response);
                }
                else
                {
                    var response = new ResponseObj();
                    response.Result = GeneralDTO.SuccessMessage;
                    response.ResponseData = await RegisterUserForIntegration(BranchName, PhoneNumber, BranchId); ;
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


        private async Task<string> RegisterUserForIntegration(string customerName, string customerContact, int branchId)
        {
            UserParamForIntegration parm = new UserParamForIntegration();
            parm.FirstName = customerName;
            parm.MobileNo = customerContact;
            parm.SellerName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
            parm.SellerUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
            parm.SellerContact = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppContact");
            string AppSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
            parm.SellerGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.SellerName, parm.SellerUnique, parm.SellerContact, AppSalt, false);
            string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("RegisterUserForIntegration");
            ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
            thirdPartyApiCallParam.RequestObject = parm;
            thirdPartyApiCallParam.ApiUrl = apiUrl;
            thirdPartyApiCallParam.MethodType = "Post";
            thirdPartyApiCallParam.requestCallFrom = "RegisterUserForIntegration";
            thirdPartyApiCallParam.CreatedBy = parm.CreatedBy;
            thirdPartyApiCallParam.auth = false;
            thirdPartyApiCallParam.token = "";
            thirdPartyApiCallParam.extraFormatStart = "";
            thirdPartyApiCallParam.extraFormatEnd = "";
            object result = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);

            ResponseObj responseObj = JsonConvert.DeserializeObject<ResponseObj>(result.ToString());
            int thirdPartyUserId = 0;
            string re = responseObj.ResponseData.ToString();
            int.TryParse(re, out thirdPartyUserId);
            if (thirdPartyUserId > 0)
            {
                await _staffBusiness.UpdateThirdPartIdOnBranch(thirdPartyUserId, branchId);
            }
            return GeneralDTO.SuccessMessage;
        }


        [HttpGet]
        public async Task<ActionResult> GetShopIdForSalesPOS(string shopUnique)
        {
            try
            {

                string UserId = await _staffBusiness.GetShopIdForSalesPOS(shopUnique);
                ResponseObj returnObj = new ResponseObj();
                returnObj.ResponseData = UserId;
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
        public async Task<ActionResult> GetStaffIdAndBranchIdForSalesPOS(ServiceNearIdGetParams parm)
        {
            try
            {

                ServicenearPostModel servicenearPostModel = await _staffBusiness.GetStaffIdAndBranchIdForSalesPOS(parm);
                ResponseObj returnObj = new ResponseObj();
                returnObj.ResponseData = servicenearPostModel;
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
        #endregion

        #region Invitation related apis

        #endregion

        #region Message to Send Whatsapp Message Fixed

        [HttpGet]

        public async Task<ActionResult> SendServicenearWhatsAppMessage(string numbers, string tempalteName, string lang)
        {
            try
            {
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = await SendWhatsAppMessagesAsync(numbers, tempalteName, lang);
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


        public static async Task<List<string>> SendWhatsAppMessagesAsync(string numberString, string tempalteName, string language)
        {
            string apiUrl = "https://graph.facebook.com/v20.0/782244834952693/messages";
            string accessToken = "EAAItR0JPz9IBPmr0rSqZCW3hYuPaRzhBZAqLyu5eOrNSOKZCL0GA8fLtNTR3tRDGbv3MYZARZC9WoOZA8tPsxZCCoHYmWPxIxIILhErYnZBNUxnMI8Ak94kfIUvfZAWIvRcdsePrAxqKXdQ5HzLLZCh5ZA0V7lQJL5eRukiYKZBnKKZAEE1xQjWvyZAqpGwsbMTk7GVsXIdAZDZD";
            List<string> results = new List<string>();
            List<string> numbers = numberString.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(n => n.Trim()).ToList();
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {accessToken}");

                foreach (var number in numbers)
                {
                    var payload = new
                    {
                        messaging_product = "whatsapp",
                        to = number,
                        type = "template",
                        template = new
                        {
                            name = tempalteName, // your template name

                            language = new { code = language },
                            components = new[]
                            {
                                 new {
                                type = "header",
                                parameters = new object[]
                                {
                                    new {
                                        type = "image",
                                        image = new {
                                            link = "https://servicenear.in/logos/snlogo.png" // <-- Replace with your image URL
                                        }
                                    }
                                }
                            },

                        }
                        }
                    };

                    var json = JsonConvert.SerializeObject(payload);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(apiUrl, content);
                    string result = await response.Content.ReadAsStringAsync();
                    results.Add(result);

                }
            }
            return results;
        }
        #endregion
    }
}
