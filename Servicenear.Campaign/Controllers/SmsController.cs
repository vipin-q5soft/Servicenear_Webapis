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
using Servicenear.CampaignApi.App_Start;

namespace Servicenear.CampaignApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class SmsController : DomainBaseController
    {
        readonly ISMSB _smsBusiness;




        readonly IMemoryCache MemoryCacher;
        readonly IConfiguration configuration;
        readonly IWebHostEnvironment env;
        public SmsController(ISMSB smsB, IMemoryCache memoryCacher, IConfiguration config) : base(config)
        {
            _smsBusiness = smsB;
            configuration = config;
            this.MemoryCacher = memoryCacher;
        }


        [HttpGet]
        public async Task<ActionResult> GetMessageLogs(int branchId)
        {
            try
            {
                return (ActionResult)await WrapSingleResult(() => _smsBusiness.GetMessages(branchId));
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
        public async Task<ActionResult> IsSmsSentForJob(string jobNumber, int branchId)
        {
            try
            {
                return (ActionResult)await WrapSingleResult(() => _smsBusiness.IsSmsSentForJob(jobNumber, branchId));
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

        //[HttpPost]
        //public ActionResult WorkOrderCreated(InsertWorkOrderQueue workOrderQueue)
        //{
        //    //if (workOrderQueue == null)
        //    //    throw new HttpResponseException(HttpStatusCode.BadRequest);
        //    try
        //    {

        //        workOrderQueue.IsValid();

        //        MessageQueueConfig.Publish(MessageQueueConfig.WorkOrderCreated_Queue, workOrderQueue);
        //        return Ok();
        //    }
        //    catch (ValidationException ex)
        //    {
        //        var response = new ResponseObj();
        //        response.Result = GeneralDTO.FailedMessage;
        //        response.ResponseData = ex.Message;
        //        return Ok(response);
        //    }
        //    catch (DomainException ex)
        //    {
        //        var response = new ResponseObj();
        //        response.Result = GeneralDTO.FailedMessage;
        //        response.ResponseData = ex.Message;
        //        return Ok(response);
        //    }
        //    catch (ArgumentException ar)
        //    {
        //        var response = new ResponseObj();
        //        response.Result = GeneralDTO.FailedMessage;
        //        response.ResponseData = ar.Message;
        //        return Ok(response);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, ex);
        //    }
        //}




        //[HttpPost]
        //public ActionResult WorkOrderUpdated(WorkOrderUpdatedQueue updateWorkOrder)
        //{
        //    //if (updateWorkOrder == null)
        //    //    throw new HttpResponseException(HttpStatusCode.BadRequest);
        //    try
        //    {

        //        updateWorkOrder.Validate();

        //        MessageQueueConfig.Publish(MessageQueueConfig.WorkOrderUpdated_Queue, updateWorkOrder);
        //        return Ok();
        //    }
        //    catch (ValidationException ex)
        //    {
        //        var response = new ResponseObj();
        //        response.Result = GeneralDTO.FailedMessage;
        //        response.ResponseData = ex.Message;
        //        return Ok(response);
        //    }
        //    catch (DomainException ex)
        //    {
        //        var response = new ResponseObj();
        //        response.Result = GeneralDTO.FailedMessage;
        //        response.ResponseData = ex.Message;
        //        return Ok(response);
        //    }
        //    catch (ArgumentException ar)
        //    {
        //        var response = new ResponseObj();
        //        response.Result = GeneralDTO.FailedMessage;
        //        response.ResponseData = ar.Message;
        //        return Ok(response);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, ex);
        //    }
        //}


        //[HttpPost]
        //public async Task<ActionResult> SendCampaign(CampaignModel campaignModel)
        //{
           
        //    try
        //    {

        //        campaignModel.Validate();
        //        MessageQueueConfig.Publish(MessageQueueConfig.SMSCampaign_Queue, (campaignModel));
        //        return Ok();
        //    }
        //    catch (ValidationException ex)
        //    {
        //        var response = new ResponseObj();
        //        response.Result = GeneralDTO.FailedMessage;
        //        response.ResponseData = ex.Message;
        //        return Ok(response);
        //    }
        //    catch (DomainException ex)
        //    {
        //        var response = new ResponseObj();
        //        response.Result = GeneralDTO.FailedMessage;
        //        response.ResponseData = ex.Message;
        //        return Ok(response);
        //    }
        //    catch (ArgumentException ar)
        //    {
        //        var response = new ResponseObj();
        //        response.Result = GeneralDTO.FailedMessage;
        //        response.ResponseData = ar.Message;
        //        return Ok(response);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, ex);
        //    }
        //}



    }
}
