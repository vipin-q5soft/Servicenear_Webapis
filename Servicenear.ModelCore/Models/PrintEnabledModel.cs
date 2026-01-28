using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class PrintEnabledModel
    {
        public PrinterSettings PrintSettings { get; set; }
        public bool PrintEnabled { get; set; }
        public string PrintSettingsJson { get; set; }
    }
}
