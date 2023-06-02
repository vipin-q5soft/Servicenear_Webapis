using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class ResponseObj
    {
        public string ReleaseVersion { get; }
        public ResponseObj()
        {
           // this.ApiVersion ="14.5";
            this.ReleaseVersion = "Release_Version_1.0.1";

        }

     
        //public string ApiVersion { get; }
        public string Result { get; set; }
        public object ResponseData { get; set; }
        public string SpecialMessage { get; set; }
    }
}
