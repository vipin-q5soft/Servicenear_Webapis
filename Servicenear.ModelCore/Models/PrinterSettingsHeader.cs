using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class PrinterSettingsHeader
    {

        public string headerlogo { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Contact { get; set; }
        public string Extras { get; set; }
        public string JobNumberColor { get; set; }
        public string ContactColor { get; set; }
        public string instaQr { get; set; }
        public string whatsappQr { get; set; }
        public string location { get; set; }
    }
}
