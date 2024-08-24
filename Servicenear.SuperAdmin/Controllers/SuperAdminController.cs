using Business.Shared.Security;
using Framework.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

using System;
using System.Collections.Generic;

using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Servicenear.BussinessCore.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.Hosting;
using Servicenear.ModelCore.Models;
using System.ComponentModel.DataAnnotations;
using Servicenear.BussinessCore.Implementations;

namespace Servicenear.SuperadminAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class SuperAdminController : DomainBaseController
    {
        readonly ISuperAdminB _superAdminBussiness;
        readonly IWorkOrderB _workOrderB;
        readonly IMemoryCache MemoryCacher;
        readonly IConfiguration configuration;
        readonly IWebHostEnvironment env;
        public SuperAdminController(ISuperAdminB superAdmin, IWorkOrderB workWorderB, IMemoryCache memoryCacher, IConfiguration config) : base(config)
        {
            _workOrderB = workWorderB;
            _superAdminBussiness = superAdmin;
            configuration = config;
            this.MemoryCacher = memoryCacher;
        }

        [HttpPost]

        public async Task<ActionResult> ServicenearSuperLoginAsync([FromBody] LoginSearchParams parm)
        {
            try
            {
                ResponseObj response = new ResponseObj();
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                if (parm.Password == Q5Pin && parm.UserName == "q5owners")
                {
                    response.Result = GeneralDTO.SuccessMessage;
                    response.ResponseData = GeneralDTO.SuccessMessage;
                    return Ok(response);
                }

                else
                {
                    response.ResponseData = "Login Failed";
                    response.Result = GeneralDTO.FailedMessage;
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

        public async Task<ActionResult> SuperAdminLoginAsync([FromBody] LoginSearchParams searchParms)
        {
            try
            {
                ResponseObj response = new ResponseObj();
                string LastUpdateDate = configuration.GetSection("AppSettings").GetValue<string>("LastUpdateDate");
                var loginStatus = await _superAdminBussiness.SuperAdminLoginAsync(searchParms, LastUpdateDate);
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

        public async Task<ActionResult> GetUsersForSuperAdmin([FromBody] BranchModel parms)
        {
            try
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = await _superAdminBussiness.GetUsersForSuperAdmin(parms);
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

        public async Task<ActionResult> MakeSuperAdmin([FromBody] SuperAdminModel parms)
        {
            try
            {
                var result = await _superAdminBussiness.MakeSuperAdmin(parms);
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

        public async Task<ActionResult> GetWorkOrdersWithTotalForSuperAdmin(SearchParms Parms)
        {
            try
            {
                var result = await _workOrderB.GetWorkOrdersWithTotalForSuperAdmin(Parms);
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

        public async Task<ActionResult> GetUsageInvoices(AnalysticsParam Parms)
        {

            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (Parms.Q5Pin == Q5Pin)
                {

                    var result = await _workOrderB.GetUsageInvoices(Parms.FromDate, Parms.ToDate);
                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;

                }
                else
                {
                    responseobj.ResponseData = "Unauthorized";
                    responseobj.Result = GeneralDTO.FailedMessage;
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
        public async Task<ActionResult> GetTotalCountAndTodaysTotal(string BranchType)
        {
            try
            {

                var result = await _workOrderB.GetTotalCountAndTodaysTotal(BranchType);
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

        [HttpGet]
        public async Task<ActionResult> GetBranchWorkCountDetails(string BranchType)
        {
            try
            {

                var result = await _workOrderB.GetBranchWorkOrderCount(BranchType);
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
        public async Task<ActionResult> GetTotalCountAndTodaysTotal(BranchTypeModel parm)
        {
            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                if (parm.AccessKey == Q5Pin)
                {

                    var result = await _workOrderB.GetTotalCountAndTodaysTotal(parm.BranchType);
                    ResponseObj responseobj = new ResponseObj();
                    responseobj.Result = GeneralDTO.SuccessMessage;
                    responseobj.ResponseData = result;
                    return Ok(responseobj);

                }
                else
                {
                    return Unauthorized();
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
        public async Task<ActionResult> GetBranchWorkOrderCount(BranchTypeModel parm)
        {
            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                if (parm.AccessKey == Q5Pin)
                {

                    var result = await _workOrderB.GetBranchWorkOrderCount(parm.BranchType);
                    ResponseObj responseobj = new ResponseObj();
                    responseobj.Result = GeneralDTO.SuccessMessage;
                    responseobj.ResponseData = result;
                    return Ok(responseobj);
                }
                else
                {
                    return Unauthorized();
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

        public async Task<ActionResult> SaveRemoteConfig(RemoteConfigParam param)
        {
            try
            {

                if (param.authKey == configuration.GetSection("AppSettings").GetValue<string>("Q5Pin"))
                {
                    string filePath = configuration.GetSection("AppSettings").GetValue<string>("RemoteConfigPath");

                    try
                    {
                        System.IO.File.Delete(filePath);
                    }
                    catch
                    {

                    }
                    System.IO.File.WriteAllText(filePath, param.content);
                    ResponseObj responseobj = new ResponseObj();
                    responseobj.Result = GeneralDTO.SuccessMessage;
                    responseobj.ResponseData = "Remote Config Updated";
                    return Ok(responseobj);
                }
                else
                {
                    ResponseObj responseobj = new ResponseObj();
                    responseobj.Result = GeneralDTO.FailedMessage;
                    responseobj.ResponseData = "Unathorized";
                    return Ok(responseobj);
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

        public async Task<ActionResult> AnalyticsForInvoice(AnalysticsParam Parms)
        {

            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (Parms.Q5Pin == Q5Pin)
                {

                    var result = await _workOrderB.AnalyticsForInvoice(Parms);
                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;

                }
                else
                {
                    responseobj.ResponseData = "Unauthorized";
                    responseobj.Result = GeneralDTO.FailedMessage;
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

        public async Task<ActionResult> GetShopOutstandingAmount(int BranchId, string SecurityKey)
        {

            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (SecurityKey == Q5Pin)
                {

                    var result = await _workOrderB.GetShopOutstandingAmount(BranchId);
                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;

                }
                else
                {
                    responseobj.ResponseData = "Unauthorized";
                    responseobj.Result = GeneralDTO.FailedMessage;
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

        public async Task<ActionResult> GetBranchStatus(int BranchId, string SecurityKey)
        {
            try
            {

                UserWiseVersionModel result = await _workOrderB.GetBranchStatus(BranchId);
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
        public async Task<ActionResult> GetUsageInvoicesByBranch(BranchModel param)
        {
            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (param.SecurityKey == Q5Pin)
                {

                    var result = await _workOrderB.GetUsageInvoicesByBranch(Convert.ToInt32(param.BranchID));
                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;

                }
                else
                {
                    responseobj.ResponseData = "Unauthorized";
                    responseobj.Result = GeneralDTO.FailedMessage;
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
        public async Task<ActionResult> GetInvoicePayments(BranchModel param)
        {
            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (param.SecurityKey == Q5Pin)
                {

                    var result = await _workOrderB.GetInvoicePayments(Convert.ToInt32(param.BranchID));
                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;

                }
                else
                {
                    responseobj.ResponseData = "Unauthorized";
                    responseobj.Result = GeneralDTO.FailedMessage;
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
        public async Task<ActionResult> UpdatePaymentStatus(InvoicePaymentParam param)
        {
            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (param.SecurityKey == Q5Pin)
                {

                    var result = await _workOrderB.UpdatePaymentStatus(param);
                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;

                }
                else
                {
                    responseobj.ResponseData = "Unauthorized";
                    responseobj.Result = GeneralDTO.FailedMessage;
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
        public async Task<ActionResult> UpdateDifferentStatusesByType(UpdatingStatusTypeParam param)
        {
            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (param.SecurityKey == Q5Pin)
                {

                    var result = await _workOrderB.UpdateDifferentStatusesByType(param);
                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;

                }
                else
                {
                    responseobj.ResponseData = "Unauthorized";
                    responseobj.Result = GeneralDTO.FailedMessage;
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
        public async Task<ActionResult> UpdateMonthlyCreditLimit(MonthlyCreditLimitParam param)
        {
            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (param.SecurityKey == Q5Pin)
                {

                    var result = await _workOrderB.UpdateMonthlyCreditLimit(param.BranchId, param.MonthlyCreditLimit);
                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;

                }
                else
                {
                    responseobj.ResponseData = "Unauthorized";
                    responseobj.Result = GeneralDTO.FailedMessage;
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
        public async Task<ActionResult> DeleteInvoicePayment(StaffDeleteModel param)
        {
            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (param.SecurityKey == Q5Pin)
                {

                    var result = await _workOrderB.DeleteInvoicePayment(param);
                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;

                }
                else
                {
                    responseobj.ResponseData = "Unauthorized";
                    responseobj.Result = GeneralDTO.FailedMessage;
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
        public async Task<ActionResult> GetPaymentDetailsByBranch(BranchModel param)
        {

            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (param.SecurityKey == Q5Pin)
                {


                    var result = await _workOrderB.GetPaymentDetailsByBranch(param);
                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;

                }
                else
                {
                    responseobj.ResponseData = "Unauthorized";
                    responseobj.Result = GeneralDTO.FailedMessage;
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
        public async Task<ActionResult> GetPaymentDetailsForAllBranch(SecurityKeyParam param)
        {

            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (param.SecurityKey == Q5Pin)
                {


                    var result = await _workOrderB.GetPaymentDetailsForAllBranch();
                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;

                }
                else
                {
                    responseobj.ResponseData = "Unauthorized";
                    responseobj.Result = GeneralDTO.FailedMessage;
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

        public async Task<ActionResult> UpdateAccountingDiff(string securityKey, int branchId)
        {

            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (securityKey == Q5Pin)
                {

                    var result = await _workOrderB.GetShopOutStandingAmountForUpdatingDifferenceAmount(branchId);
                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;

                }
                else
                {
                    responseobj.ResponseData = "Unauthorized";
                    responseobj.Result = GeneralDTO.FailedMessage;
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

        public async Task<ActionResult> GetShopOutStandingAmountForCheck(string securityKey, int branchId)
        {

            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (securityKey == Q5Pin)
                {

                    var result = await _workOrderB.GetShopOutStandingAmountForCheck(branchId);
                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;

                }
                else
                {
                    responseobj.ResponseData = "Unauthorized";
                    responseobj.Result = GeneralDTO.FailedMessage;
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
        public async Task<ActionResult> ChangePaymentBannerStatus(PaymentBannerModel param)
        {
            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (param.SecurityKey == Q5Pin)
                {

                    var result = await _workOrderB.ChangePaymentBanner(param);

                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;

                }
                else
                {
                    responseobj.ResponseData = "Unauthorized";
                    responseobj.Result = GeneralDTO.FailedMessage;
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
    }
}
