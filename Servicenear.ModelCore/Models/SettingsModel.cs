using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class SettingsModel
    {
        public string ID { get; set; }
        public string SettingName { get; set; }
        public string SettingValue { get; set; }
        public string Selected { get; set; }
    }
}
