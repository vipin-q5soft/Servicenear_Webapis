using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class PrinterSettings
    {
        public bool PrintCopy { get; set; }
        public PrinterSettingsHeader PrintHeader { get; set; }
        public string ConditionHeader { get; set; }
        public List<PrinterConditions> Conditions { get; set; }




    }
}
