using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Framework.Shared;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.ModelCore.Models;

namespace Servicenear.UtilitesApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]


    public class UsermanagementController : DomainBaseController
    {
        readonly IWorkOrderB _workOrderB;

        readonly IMemoryCache MemoryCacher;
        readonly IConfiguration configuration;
        readonly IWebHostEnvironment env;

        public UsermanagementController(IWorkOrderB workOrderB, IMemoryCache memoryCacher, IConfiguration config) : base(config)
        {
            _workOrderB = workOrderB;
            configuration = config;
            this.MemoryCacher = memoryCacher;
        }


        #region User Wise Job APIS
        [HttpPost]
      
        public async Task<ActionResult> InsertUserWiseJobCost(JobCostParams Parms)
        {
            try
            {
                ResponseObj responseobj = new ResponseObj();
                if (Parms == null)
                {
                    responseobj.ResponseData = "Invalid Parameters";
                    responseobj.Result = GeneralDTO.FailedMessage;
                }
                else
                {
                    string result = await _workOrderB.InsertUserWiseJobCost(Parms);

                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;
                }
                return Ok(responseobj); ;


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
      
        public async Task<ActionResult> UpdateUserWiseJobCost(List<UserJobParamsForUpdate> Parms)
        {
            try
            {
                string result = await _workOrderB.UpdateUserWiseJobCost(Parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.ResponseData = result;
                responseobj.Result = GeneralDTO.SuccessMessage;
                return Ok(responseobj); ;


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
      
        public async Task<ActionResult> GetUserWiseJobList(UserIDParam parms)
        {
            try
            {
                ResponseObj responseobj = new ResponseObj();
                var result = await _workOrderB.GetUserWiseJobList(parms);
                responseobj.ResponseData = result;
                responseobj.Result = GeneralDTO.SuccessMessage;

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
      
        public async Task<ActionResult> GetUserWiseJobCost(BranchDateParam parms)
        {
            try
            {
                ResponseObj responseobj = new ResponseObj();
                var result = await _workOrderB.GetUserWiseJobCost(parms);
                responseobj.ResponseData = result;
                responseobj.Result = GeneralDTO.SuccessMessage;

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
      
        public async Task<ActionResult> UpdateUserJobCost(List<UserJobParamsForUpdate> Parms)
        {
            try
            {
                ResponseObj responseobj = new ResponseObj();
                var result = await _workOrderB.UpdateUserJobCost(Parms);
                responseobj.ResponseData = result;
                responseobj.Result = GeneralDTO.SuccessMessage;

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
    }
}
