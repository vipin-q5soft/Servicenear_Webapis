using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ThirdPartyApiCallParam
    {

        public object RequestObject { get; set; }
        public string ApiUrl { get; set; }
        public string MethodType { get; set; }
        public string requestCallFrom { get; set; }
        public int CreatedBy { get; set; }
        public bool auth { get; set; }
        public string token { get; set; }
        public string extraFormatStart { get; set; }
        public string extraFormatEnd { get; set; }
        public Dictionary<string, string> headers { get; set; }
    }
}
