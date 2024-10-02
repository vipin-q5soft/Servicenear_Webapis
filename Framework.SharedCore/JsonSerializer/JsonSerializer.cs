using System;
using Newtonsoft.Json.Linq;

namespace Framework.SharedCore.JsonSerializer
{
    public class MyJsonSerializer
    {

        static readonly string jsonString = @"
{
    ""NewFormVisibilityIds"": [57, 318, 453, 1113, 1114, 1562, 2068],
    ""SubscriptionModuleEnabled"": [""yes""],
    ""DefaultSubscriptionForNewUser"": [1, 2, 4],
    ""SubscriptionModule"": [57, 318, 453, 1113, 1114, 1562, 2068],
    ""advanced_report"": [87, 318, 453, 616, 1113, 1114, 1562, 1662, 1767, 119, 793, 1985, 1864, 1],
    ""status_report"": [87, 318, 453, 616, 1, 1113, 1114, 1562, 119, 1880],
    ""shop_sms_enabled"": [57, 318, 453, 616, 1, 1113, 1114, 1562],
    ""paid_shop_report"": [781, 782, 785, 273, 1, 968, 1218, 1113, 1114, 1218, 1562, 1767, 119, 1]
}";


        public static JObject GetJsonObject(string jsonString)
        {
            JObject jsonObject = JObject.Parse(jsonString);


            return jsonObject;
        }


        public static JArray GetJsonArrayUsing(string keyName)
        {
            var jsonObject = GetJsonObject(jsonString);


            if (string.IsNullOrEmpty(keyName))
                throw new ArgumentNullException(nameof(keyName));

            return (JArray)jsonObject[keyName];
        }


    }
}
