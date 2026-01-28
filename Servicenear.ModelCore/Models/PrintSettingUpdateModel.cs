using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class PrintSettingUpdateModel
    { 
        public int BranchId { get; set; }
        public string PrintSettings { get; set; }
        public bool EnabledPrint { get; set; }=true;
    }
}
