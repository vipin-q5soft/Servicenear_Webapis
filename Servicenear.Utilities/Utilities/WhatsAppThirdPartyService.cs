using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.SharedCore.UtilitiyFunctions;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Servicenear.BussinessCore.UtilitiyFunctions;
using Servicenear.ModelCore.Models;
using Servicenear.ModelCore.Models.WhatAppModels;

namespace Servicenear.UtilitesApi.Utilities
{
    /// <summary>
    /// whatapp third party service integration
    /// </summary>
    public class WhatsAppThirdPartyService
    {
        readonly IConfiguration configuration;
        readonly IUtilitesFunctions _utilitesFunctions;
        public WhatsAppThirdPartyService(IConfiguration config, IUtilitesFunctions utilites)
        {
            configuration = config;
            _utilitesFunctions = utilites;
        }

        public async Task<ResponseObj> SendWhatsAppMessageUsingThirdPartyAPI(WhatApiRequestWithAppAuthParam parm)
        {
//            var apiUrl = configuration.GetSection("WhatAppSettings").GetValue<string>("WhatAppApiUrl");

            parm.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
            parm.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
            string AppSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
            parm.AppGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.AppName, parm.AppUnique, "", AppSalt, false);
            ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
            thirdPartyApiCallParam.RequestObject = parm;
            thirdPartyApiCallParam.ApiUrl = parm.ApiUrl;
            thirdPartyApiCallParam.MethodType = "Post";
            thirdPartyApiCallParam.CreatedBy = 1;
            thirdPartyApiCallParam.auth = false;
            thirdPartyApiCallParam.headers = new Dictionary<string, string>
            {
                { "X-Seller-Uuid", parm.SellerGuid }
            };
            object result = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);
            ResponseObj responseObj = JsonConvert.DeserializeObject<ResponseObj>(result.ToString());
            return responseObj;
        }
    }


}

