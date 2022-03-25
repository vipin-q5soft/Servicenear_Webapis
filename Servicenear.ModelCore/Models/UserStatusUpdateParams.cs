using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class UserStatusUpdateParams
    {
        public string ID { get; set; }
        public string ActiveValue { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }

    }
}
