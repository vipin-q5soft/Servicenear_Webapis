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
using System.Net.Http;
using System.Net;

namespace Servicenear.UtilitesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class SMSCampaignController : DomainBaseController
    {
        readonly ISMSCampaignB _smsCampaingB;
        readonly IMemoryCache MemoryCacher;
        readonly IConfiguration configuration;
        readonly IWebHostEnvironment env;
        public SMSCampaignController(ISMSCampaignB smsCampaingB, IMemoryCache memoryCacher, IConfiguration config) : base(config)
        {
            _smsCampaingB = smsCampaingB;
            configuration = config;
            this.MemoryCacher = memoryCacher;
        }


        #region For Admin
        [HttpGet]
     
        public async Task<ActionResult> GetSMSCampaignsForAdmin()
        {
            try
            {
                IEnumerable<SMSCampaignModel> result = await _smsCampaingB.GetSMSCampaignsForAdmin();
                ResponseObj responseobj = new ResponseObj();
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
        #region Manage Campaign 
        [HttpPost]
     
        public async Task<ActionResult> GetSMSCampaigns(BranchParms Parms)
        {
            try
            {
                IEnumerable<SMSCampaignModel> result = await _smsCampaingB.GetSMSCampaigns(Parms);
                ResponseObj responseobj = new ResponseObj();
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
     
        public async Task<ActionResult> SaveSMSCampaign(SMSCampaignParams Parms)
        {
            try
            {
                string result = await _smsCampaingB.SaveSMSCampaign(Parms);
                ResponseObj responseobj = new ResponseObj();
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
        [HttpGet]
     
        public async Task<ActionResult> GetStringLength(string a)
        {
            try
            {
                string result = a.Length.ToString();
                ResponseObj responseobj = new ResponseObj();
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
     
        public async Task<ActionResult> UpdateSMSCampaign(CampaignUpdateParams Parms)
        {
            try
            {
                string result = await _smsCampaingB.UpdateSMSCampaign(Parms);
                ResponseObj responseobj = new ResponseObj();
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
     
        public async Task<ActionResult> UpdateSMSCampaignDetails(CampaignDeailsUpdateParms parms)
        {
            try
            {
                string result = await _smsCampaingB.UpdateSMSCampaignDetails(parms.selectedCustomers, parms.removedCustomers, parms.header);
                ResponseObj responseobj = new ResponseObj();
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
     
        public async Task<ActionResult> SaveSMSCampaignDetails(CampaignDetailsParams parms)
        {
            try
            {
                string result = await _smsCampaingB.SaveSMSCampaignDetails(parms.details, parms.header);
                ResponseObj responseobj = new ResponseObj();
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
     
        public async Task<ActionResult> GetSelectedCustomers(CampaignEditParam parms)
        {
            try
            {
                var result = await _smsCampaingB.GetSelectedCustomers(parms);
                ResponseObj responseobj = new ResponseObj();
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
     
        public async Task<ActionResult> GetSelectedCampaignForAdmin(CampaignEditParam parms)
        {
            try
            {
                var result = await _smsCampaingB.GetSelectedCampaignForAdmin(parms);
                ResponseObj responseobj = new ResponseObj();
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
     
        public async Task<ActionResult> GetSelectedCampaign(CampaignEditParam parms)
        {
            try
            {
                var result = await _smsCampaingB.GetSelectedCampaign(parms);
                ResponseObj responseobj = new ResponseObj();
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
     
        public async Task<ActionResult> ScheduleCampaign(ScheduleCampaignParms parms)
        {
            try
            {
                var result = await _smsCampaingB.ScheduleCampaign(parms);
                ResponseObj responseobj = new ResponseObj();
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
     
        public async Task<ActionResult> GetCampaignSMSCount(CampaignSendParam parms)
        {
            try
            {
                var result = await _smsCampaingB.GetCampaignSMSCount(parms);
                ResponseObj responseobj = new ResponseObj();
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
        #region Send Campaign
        [HttpPost]
     
        public async Task<ActionResult> SendSMSCampaign(CampaignSendParam parms)
        {
            try
            {
                CampaignModel result = await _smsCampaingB.SendSMSCampaign(parms);
                if (result != null)
                {
                    SendCampaign(result);
                }
                ResponseObj responseobj = new ResponseObj();
                responseobj.ResponseData = GeneralDTO.SuccessMessage;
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
     
        public async Task<ActionResult> SendTestSMSCampaign(CampaignSendParam parms)
        {
            try
            {
                string result = await _smsCampaingB.GetCampaignMessageForTest(parms);
                CampaignModel campModel = new CampaignModel();
                campModel.CampaignID = parms.CampID;
                campModel.CustomerIDs = "0";
                campModel.PhoneNumbers = parms.TestMobileNumbers;
                campModel.MessageDetails = result;

                SendCampaign(campModel);



                ResponseObj responseobj = new ResponseObj();
                responseobj.ResponseData = GeneralDTO.SuccessMessage;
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

        private async void SendCampaign(CampaignModel parm)
        {
            using (var client = new HttpClient())
            {
                //var userparam = new UserParms();
                //userparam.username = "aconnuser8@gmail.com";
                //userparam.password = "123456";
                //userparam.grant_type = "password";

                // var json = JsonConvert.SerializeObject(parm);
                var campModel = new List<KeyValuePair<string, string>>();
                campModel.Add(new KeyValuePair<string, string>("CampaignID", parm.CampaignID.ToString()));
                campModel.Add(new KeyValuePair<string, string>("CustomerIDs", parm.CustomerIDs.ToString()));
                campModel.Add(new KeyValuePair<string, string>("MessageDetails", parm.MessageDetails.ToString()));
                campModel.Add(new KeyValuePair<string, string>("PhoneNumbers", parm.PhoneNumbers.ToString()));

                client.DefaultRequestHeaders.TryAddWithoutValidation("Content-Type", "application/x-www-form-urlencoded; charset=utf-8");
                
                var data = new FormUrlEncodedContent(campModel);
                string api = configuration.GetSection("AppSettings").GetValue<string>("CampaignSendAPI");
                HttpResponseMessage response = client.PostAsync(api, data).Result;  // Blocking call!  
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Request Message Information:- \n\n" + response.RequestMessage + "\n");
                    Console.WriteLine("Response Message Header \n\n" + response.Content.Headers + "\n");
                    // Get the response
                    var customerJsonString = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("Your response data is: " + customerJsonString);

                    // Deserialise the data (include the Newtonsoft JSON Nuget package if you don't already have it)
                    ResponseObj deserializedAppVersion = JsonConvert.DeserializeObject<ResponseObj>(custome‌​rJsonString);
                    //lblAppVersion.Text = deserializedAppVersion.ApiVersion;
                    //lblAppUpdateMessage.Text = deserializedAppVersion.Result;
                    // Do something with it
                }

            }

        }


        #endregion
        #region Updating Delivery
        private async Task<object> GetDeliveryReport(string CampID)
        {
            string _apiUrl = configuration.GetSection("AppSettings").GetValue<string>("GetStatusAPI");

           // ConfigurationManager.AppSettings["GetStatusAPI"];

            _apiUrl = _apiUrl + "&campId=" + CampID;
            var webRequest = WebRequest.Create(_apiUrl);
            if (webRequest != null)
            {
                webRequest.Method = "GET";
                webRequest.Timeout = 12000;
                webRequest.ContentType = "application/json";
                string XApiKey = configuration.GetSection("AppSettings").GetValue<string>("APIKEY");
              //  ConfigurationManager.AppSettings["APIKEY"].ToString();
                webRequest.Headers.Add("X-Api-Key", XApiKey);
                webRequest.UseDefaultCredentials = true;
                webRequest.PreAuthenticate = true;
                webRequest.Credentials = CredentialCache.DefaultCredentials;
                //  System.Net.WebResponse response = webRequest.GetResponse();
                using (System.IO.Stream s = webRequest.GetResponse().GetResponseStream())
                {
                    using (System.IO.StreamReader sr = new System.IO.StreamReader(s))
                    {
                        string jsonResponse = sr.ReadToEnd();
                        //DeliveryReportModel deserializedAppVersion = JsonConvert.DeserializeObject<DeliveryReportModel>(@"{'status':'OK','data':{'status':'success','total':'4','pages':1,'current':1,'report':[{'mobile':' + 919633777066','dateTime':'27 - 12 - 2019 19:29:34','dlr':'DELIVERED'},{'mobile':' + 919037824614','dateTime':'27 - 12 - 2019 19:29:34','dlr':'DELIVERED'},{'mobile':' + 917356180180','dateTime':'27 - 12 - 2019 19:29:34','dlr':'DELIVERED'},{'mobile':' + 919349667475','dateTime':'27 - 12 - 2019 19:29:34','dlr':'DELIVERED'}]}}");
                        DeliveryReportModel deserializedAppVersion = JsonConvert.DeserializeObject<DeliveryReportModel>(jsonResponse);
                        return deserializedAppVersion.data != null ? deserializedAppVersion.data.report : null;
                        // Console.WriteLine(String.Format("Response: {0}", jsonResponse));
                    }
                }
            }
            else
                return null;
          

        }
        //----------------
        [HttpGet]
     
        public async Task<ActionResult> UpdateCampaignDeliveryDetails()
        {
            try
            {
                List<DeliveryReportCampReport> campaignReportList = new List<DeliveryReportCampReport>();
                IEnumerable<CampIDModel> result = await _smsCampaingB.GetDistictCampID();
                foreach (CampIDModel camp in result)
                {
                    if (camp.SMSQCampID != null)
                    {
                        object deliveryReport = await GetDeliveryReport(camp.SMSQCampID);
                        if (deliveryReport != null)
                        {
                            // campaignReportList.AddRange(deliveryReport);
                            await _smsCampaingB.UpdateDeliveryStatus((List<DeliveryReportCampReport>)deliveryReport, camp.SMSQCampID);
                        }
                    }
                }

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

        #endregion

    
    
    }
}
