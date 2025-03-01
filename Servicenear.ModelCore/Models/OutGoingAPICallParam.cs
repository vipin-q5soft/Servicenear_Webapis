using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class OutGoingAPICallParam
    {
        public string ApiUrl { get; set; }
        public string RequestData { get; set; }
        public string ResponseData { get; set; }
        public string RequestCallFrom { get; set; }
        public int createdBy { get; set; }
    }
}
