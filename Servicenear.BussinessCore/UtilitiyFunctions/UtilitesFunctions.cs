using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Servicenear.BussinessCore.UtilitiyFunctions;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Dynamic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace Framework.SharedCore.UtilitiyFunctions
{
    public class UtilitesFunctions : IUtilitesFunctions
    {
        readonly IUserRepository _userRepository;
        readonly IStaffRepository _staffRepository;

        public UtilitesFunctions(IUserRepository userRepository, IStaffRepository staffRepository)
        {

            _userRepository = userRepository;
            _staffRepository = staffRepository;
        }
        #region UtilityMethods
        public string GetLongUrl(string otp, string ApplicationUrl)
        {


            string LongUrl = ApplicationUrl + "/?" + otp;
            return LongUrl;

        }
        public string GenerateAuthParams(string sellerName, string sellerUnique, string sellerContact, string sellerSalt, bool CheckWithContact)
        {
            string stringForSha = "";
            if (CheckWithContact)
            {
                stringForSha = sellerName + "|" + sellerUnique + "|" + sellerContact + "|" + sellerSalt;
            }
            else
            {
                stringForSha = sellerName + "|" + sellerUnique + "|" + sellerSalt;
            }
            string generatedSha256 = GenerateSHA256Hash(stringForSha);

            return generatedSha256;

        }
        public string GenerateSHA256Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // Convert the input string to a byte array
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);

                // Compute the hash
                byte[] hashBytes = sha256.ComputeHash(inputBytes);

                // Convert the hash byte array to a hexadecimal string
                StringBuilder hashStringBuilder = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    hashStringBuilder.Append(b.ToString("x2"));
                }

                return hashStringBuilder.ToString();
            }
        }
        public string GenerateBase64String(string input)
        {
            var plainTextBytes = Encoding.UTF8.GetBytes(input);
            return Convert.ToBase64String(plainTextBytes);
        }
        public string DecodeBase64String(string base64EncodedData)
        {
            var base64EncodedBytes = Convert.FromBase64String(base64EncodedData);
            return Encoding.UTF8.GetString(base64EncodedBytes);
        }
        public string CreateRandomPassword(int passwordLength)
        {
            string allowedChars = "AB0CD1EF2GH3IJ4KL5MN6OP7QR8ST9UVWXYZ";
            char[] chars = new char[passwordLength];
            Random rd = new Random();

            for (int i = 0; i < passwordLength; i++)
            {
                chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
            }

            return new string(chars);
        }

        public async Task<ThirdPartyBranchDetailsModel> GetThirdPartyIdForPayment(int branchId)
        {
            return await _userRepository.GetThirdPartyIdForPayment(branchId);
        }
        public async Task<int> GetBranchIdBySellerUnique(string sellerUnique)
        {
            return await _userRepository.GetBranchIdBySellerUnique(sellerUnique);
        }
        public async Task<SellerAuthParam> GetSellerAuthDetails(int branchId)
        {
            return await _userRepository.GetSellerAuthDetails(branchId);

        }
        public Task<string> getSalesPosIdByUserId(int userId)
        {
            return _userRepository.getSalesPosIdByUserId(userId);
        }
        public Task<string> getStaffNameById(int userId)
        {
            return _userRepository.getStaffNameById(userId);
        }
        //public async Task<object> CallWhatsAppApi(string baseUrl, int BranchId, string templateFor, dynamic whatsAppApiParams,
        //  int userID, string customerName, string customerContact)
        //{
        //    ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();


        //    WhatsAppApiTemplateParams whatsAppApiTemplateParams = await _workOrderRepository.GetWhatsAppSettings(BranchId);
        //    WhatsAppApiTemplate whatsAppApiTemplate = whatsAppApiTemplateParams.templates.Where(e => e.templateFor == templateFor).FirstOrDefault();
        //    if (whatsAppApiTemplate != null)
        //    {

        //        WhatsappMessageStatusPayloadParam whatsappMessageStatusPayloadParam = new WhatsappMessageStatusPayloadParam();
        //        whatsappMessageStatusPayloadParam.channelId = whatsAppApiTemplateParams.channelId;
        //        whatsappMessageStatusPayloadParam.channelType = "whatsapp";
        //        WhatsappRecipient whatsappRecipient = new WhatsappRecipient();
        //        whatsappRecipient.name = customerName;
        //        whatsappRecipient.phone = "91" + customerContact;
        //        whatsappMessageStatusPayloadParam.recipient = whatsappRecipient;
        //        WhatsappMessageType whatsappMessageType = new WhatsappMessageType();
        //        whatsappMessageType.type = "template";
        //        WhatsappTemplate whatsappTemplate = new WhatsappTemplate();


        //        string templateBodyParams = whatsAppApiTemplate.bodyParams;
        //        whatsappTemplate.templateName = whatsAppApiTemplate.templateName;


        //        whatsappTemplate.bodyValues = generateBodyParameterValuesForWhatsAppTemplate(templateBodyParams, whatsAppApiParams);

        //        //generateWhatsappBodyValues(customerName, jobNumber
        //        //, jobStatus, branchContact, branchPlace, passCode, shopName, templateName);



        //        whatsappMessageType.template = whatsappTemplate;
        //        whatsappMessageStatusPayloadParam.whatsapp = whatsappMessageType;
        //        thirdPartyApiCallParam.RequestObject = whatsappMessageStatusPayloadParam;
        //        Dictionary<string, string> headers = new Dictionary<string, string>();

        //        // Adding key-value pairs
        //        headers["apiSecret"] = whatsAppApiTemplateParams.apiSecret;
        //        headers["apiKey"] = whatsAppApiTemplateParams.apiKey;
        //        thirdPartyApiCallParam.headers = headers;

        //        thirdPartyApiCallParam.ApiUrl = baseUrl;
        //        thirdPartyApiCallParam.MethodType = "Post";
        //        thirdPartyApiCallParam.requestCallFrom = "CallWhatsAppApi-" + templateFor;
        //        thirdPartyApiCallParam.CreatedBy = userID;
        //        thirdPartyApiCallParam.auth = false;
        //        thirdPartyApiCallParam.token = "";
        //        thirdPartyApiCallParam.extraFormatStart = "";
        //        thirdPartyApiCallParam.extraFormatEnd = "";



        //        object responseObj = await CallThirdPartyApis(thirdPartyApiCallParam);
        //        return responseObj;
        //    }
        //    return null;
        //}




        public async Task<object> CallThirdPartyApis(ThirdPartyApiCallParam thirdPartyApiCallParam)
        {
            //Setting TLS 1.2 protocol
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            //Fetch the JSON string from URL.

            var requestData = JsonConvert.SerializeObject(thirdPartyApiCallParam.RequestObject);

            requestData = thirdPartyApiCallParam.extraFormatStart + requestData + thirdPartyApiCallParam.extraFormatEnd;

            var requestContent = new StringContent(requestData, Encoding.UTF8, "application/json");

            HttpClient client = new HttpClient();
            object res = new object();
            HttpResponseMessage response = new HttpResponseMessage();
            if (thirdPartyApiCallParam.auth)
            {
                client.DefaultRequestHeaders.Authorization
                                  = new AuthenticationHeaderValue("Token", thirdPartyApiCallParam.token.Trim());
            }
            if (thirdPartyApiCallParam.headers != null && thirdPartyApiCallParam.headers.Count > 0)
            {
                if (thirdPartyApiCallParam.headers.ContainsKey("apiKey") && thirdPartyApiCallParam.headers.ContainsKey("apiSecret)"))
                {
                    client.DefaultRequestHeaders.Add("apiKey", thirdPartyApiCallParam.headers["apiKey"]);
                    client.DefaultRequestHeaders.Add("apiSecret", thirdPartyApiCallParam.headers["apiSecret"]);
                }
                if (thirdPartyApiCallParam.headers.ContainsKey("X-Seller-Uuid"))
                {
                    client.DefaultRequestHeaders.Add("X-Seller-Uuid", thirdPartyApiCallParam.headers["X-Seller-Uuid"]);
                }

            }

            if (thirdPartyApiCallParam.MethodType == "Post")
            {
                if (thirdPartyApiCallParam.RequestObject != null)
                    response = await client.PostAsync(thirdPartyApiCallParam.ApiUrl.Trim(), requestContent);
                else
                    response = await client.PostAsync(thirdPartyApiCallParam.ApiUrl, null);
            }
            else if (thirdPartyApiCallParam.MethodType == "Get")
            {
                response = await client.GetAsync(thirdPartyApiCallParam.ApiUrl);
            }
            else
            {
                res = GeneralDTO.FailedMessage;
                return res;
            }

            var responseString = await response.Content.ReadAsStringAsync();

            await _userRepository.InsertIncomingApiLog(thirdPartyApiCallParam.ApiUrl, requestData, responseString, "OutGoing", thirdPartyApiCallParam.requestCallFrom);



            if (response.IsSuccessStatusCode)
            {
                if (response.Content.Headers.ContentType.MediaType == "application/xml")
                {
                    res = response.ReasonPhrase;
                }
                else
                {
                    res = JsonConvert.DeserializeObject<object>(responseString);
                }
                //}
            }
            else
            {
                res = GeneralDTO.FailedMessage;
            }
            return res;
        }
        private static object generateBodyParameterValuesForWhatsAppTemplate(string bodyParameter, dynamic bodyParameterValues)

        {
            var expando = new ExpandoObject();
            string[] bodyParameters = bodyParameter.Split(',');

            var expandoDict = (IDictionary<string, object>)expando;

            foreach (string bParam in bodyParameters)
            {
                expandoDict[bParam] = bodyParameterValues.bParam;
            }

            return expando;
        }


        public async Task<object> ConvertThirdPartyObject(object responseObj)
        {
            try
            {
                if (responseObj.ToString() != GeneralDTO.FailedMessage)
                {
                    JsonDocument doc = JsonDocument.Parse(responseObj.ToString());
                    JsonElement root = doc.RootElement;

                    string json = root.GetProperty("ResponseData").ToString();
                    try
                    {
                        object a = JsonConvert.DeserializeObject<object>(json);
                        return a;
                    }
                    catch (Exception)
                    {

                        return json;
                    }
                }
                else
                {
                    return responseObj;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<string> registerSellerForIntegration(ThirdPartySellerRegistrationParam parm, int branchId, string AppSalt, string apiUrl)
        {

            //parm.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
            //parm.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
            //string AppSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
            parm.AppGeneratedSha = GenerateAuthParams(parm.AppName, parm.AppUnique, "", AppSalt, false);
            //string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("RegisterSellerForIntegration");
            ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
            thirdPartyApiCallParam.RequestObject = parm;
            thirdPartyApiCallParam.ApiUrl = apiUrl;
            thirdPartyApiCallParam.MethodType = "Post";
            thirdPartyApiCallParam.requestCallFrom = "RegisterSellerForIntegration";
            thirdPartyApiCallParam.CreatedBy = 0;
            thirdPartyApiCallParam.auth = false;
            thirdPartyApiCallParam.token = "";
            thirdPartyApiCallParam.extraFormatStart = "";
            thirdPartyApiCallParam.extraFormatEnd = "";

            object result = await CallThirdPartyApis(thirdPartyApiCallParam);
            object branchDetails = ConvertThirdPartyObject(result);
            var branchProfile = branchDetails.GetType().GetProperty("Result");
            if (branchDetails != null)
            {
                // Get the value of the Result property (it should be a string)
                var result2 = branchProfile.GetValue(branchDetails)?.ToString();
                // Parse the JSON
                //  JObject jsonObj = JObject.Parse(result2);

                // Get value by key
                //string sellerUUID = jsonObj["SellerUUid"]?.ToString();

                //string sellerUUID = result2.GetType().GetProperty("SellerUUid").ToString();
                // Safely convert the Result to an integer
                if (IsValidJson(result2))
                {
                    var whatsappSettings = JObject.Parse(result2).SelectToken("WhatsappSettings")?.ToString();
                    await _staffRepository.UpdateSalesPOSSettingsForBranch(result2, branchId, whatsappSettings);

                    JObject obj = JObject.Parse(result2);

                    string UserId = obj["AdminUserId"]?.ToString();
                    int parsedUserId = 0;
                    int.TryParse(UserId, out parsedUserId);
                    await _staffRepository.UpdateSalesPOSUserIdForBranch(parsedUserId, parm.UserId);

                    return obj["SellerUnique"]?.ToString();
                }
                else
                {
                    await _staffRepository.UpdateSalesPOSSettingsForBranch("{\"SellerName\":\"\",\"SellerUnique\":\"\",\"SellerContact\":\"\",\"SellerSalt\":\"\",\"AdminUserId\":0,\"IsPosEnabled\":false}", branchId, "");
                    return GeneralDTO.FailedMessage;
                }

            }
            else
                return GeneralDTO.FailedMessage;
        }



        public async Task<string> TobeonlineIntegrationForBranch(ThirdPartySellerRegistrationParam parm, int branchId, string AppSalt, string apiUrl)
        {


            parm.AppGeneratedSha = GenerateAuthParams(parm.AppName, parm.AppUnique, "", AppSalt, false);

            ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
            thirdPartyApiCallParam.RequestObject = parm;
            thirdPartyApiCallParam.ApiUrl = apiUrl;
            thirdPartyApiCallParam.MethodType = "Post";
            thirdPartyApiCallParam.requestCallFrom = "RegisterSellerForIntegration";
            thirdPartyApiCallParam.CreatedBy = 0;
            thirdPartyApiCallParam.auth = false;
            thirdPartyApiCallParam.token = "";
            thirdPartyApiCallParam.extraFormatStart = "";
            thirdPartyApiCallParam.extraFormatEnd = "";

            object result = await CallThirdPartyApis(thirdPartyApiCallParam);
            object branchDetails = ConvertThirdPartyObject(result);
            var branchProfile = branchDetails.GetType().GetProperty("Result");
            if (branchDetails != null)
            {
                // Get the value of the Result property (it should be a string)
                var result2 = branchProfile.GetValue(branchDetails)?.ToString();

                // Safely convert the Result to an integer
                if (IsValidJson(result2))
                {


                    var RegisteredSellerData = JObject.Parse(result2).SelectToken("RegisteredSellerData")?.ToString();
                    var UserList = JObject.Parse(result2).SelectToken("UserList")?.ToString();
                    var ShopListForIntegration = JObject.Parse(result2).SelectToken("ShopListForIntegration")?.ToString();
                    var whatsappSettings = JObject.Parse(RegisteredSellerData).SelectToken("WhatsappSettings")?.ToString();


                    await _staffRepository.UpdateSalesPOSSettingsForBranch(RegisteredSellerData, branchId, whatsappSettings);

                    JObject obj = JObject.Parse(RegisteredSellerData);

                    string UserId = obj["AdminUserId"]?.ToString();
                    int parsedUserId = 0;
                    int.TryParse(UserId, out parsedUserId);
                    await _staffRepository.UpdateSalesPOSUserIdForBranch(parsedUserId, parm.UserId);

                    await _staffRepository.UpdateIntegratedBranchUsersSalesPosId(UserList.ToString());
                    await _staffRepository.UpdateIntegratedShopMasterSalesPosId(ShopListForIntegration.ToString());



                    return result2.ToString();
                }
                else
                {
                    await _staffRepository.UpdateSalesPOSSettingsForBranch("{\"SellerName\":\"\",\"SellerUnique\":\"\",\"SellerContact\":\"\",\"SellerSalt\":\"\",\"AdminUserId\":0,\"IsPosEnabled\":false}", branchId, "");
                    return GeneralDTO.FailedMessage;
                }

            }
            else
                return GeneralDTO.FailedMessage;
        }
        public static bool IsValidJson(string json)
        {
            try
            {
                JsonDocument.Parse(json);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public async Task<object> registerUserForIntegration(ThirdPartyUserRegisterParam parm, int idForUpate, string AppSalt, string apiUrl)
        {

            //parm.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
            //parm.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
            //string AppSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
            parm.AppGeneratedSha = GenerateAuthParams(parm.AppName, parm.AppUnique, "", AppSalt, false);
            //string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("RegisterUserForIntegration");
            ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
            thirdPartyApiCallParam.RequestObject = parm;
            thirdPartyApiCallParam.ApiUrl = apiUrl;
            thirdPartyApiCallParam.MethodType = "Post";
            thirdPartyApiCallParam.requestCallFrom = "RegisterUserForIntegration";
            thirdPartyApiCallParam.CreatedBy = 0;
            thirdPartyApiCallParam.auth = false;
            thirdPartyApiCallParam.token = "";
            thirdPartyApiCallParam.extraFormatStart = "";
            thirdPartyApiCallParam.extraFormatEnd = "";

            object result = await CallThirdPartyApis(thirdPartyApiCallParam);
            int parsedResult = 0;
            object userDetails = ConvertThirdPartyObject(result);
            var UserIdResult = userDetails.GetType().GetProperty("Result");
            if (UserIdResult != null)
            {
                // Get the value of the Result property (it should be a string)
                string result2 = UserIdResult.GetValue(userDetails)?.ToString();

                // Safely convert the Result to an integer
                int.TryParse(result2, out parsedResult);
                if (parm.UserType == "staff")
                    await _staffRepository.UpdateSalesPOSUserIdForBranch(parsedResult, idForUpate);
                if (parm.UserType == "shop")
                    await _staffRepository.UpdateSalesPOSUserIdForShop(parsedResult, idForUpate);

            }
            return result;
        }
        public string IdentifyArrayType(JArray array)
        {
            if (array.Count == 0)
                return "empty";

            var first = array[0];

            if (first.Type == JTokenType.Integer)
                return "int";

            if (first.Type == JTokenType.String)
                return "string";

            return first.Type.ToString();
        }
        public string UpdateKeyInRemoteConfig(string originalJson, string key, string valueToAdd)
        {
            // Step 1: Parse outer JSON
            JObject mainObj = JObject.Parse(originalJson);

            // Step 2: Parse inner JSON from ResponseData string
            //JObject responseObj = JObject.Parse(mainObj["ResponseData"]!.ToString());

            // Step 3: Get the array for the key
            JArray? arr = mainObj[key] as JArray;
            string type = IdentifyArrayType(arr);
            // If key doesn't exist → create array
            if (arr == null)
            {
                arr = new JArray();
                mainObj[key] = arr;
            }

            // Step 4: Add only if not already present
            if (!arr.Contains(valueToAdd))
            {
                if (type == "int")
                    arr.Add(Convert.ToInt64(valueToAdd));
            }

            // Step 5: Save inner JSON back as string
            //mainObj["ResponseData"] = mainObj.ToString(Formatting.None);

            return mainObj.ToString(Formatting.None);
        }


        #endregion


    }
}
