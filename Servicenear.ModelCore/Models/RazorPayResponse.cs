using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class RazorPayResponse
    {
        public string payments { get; set; }
        public string reference_id { get; set; }
        public string short_url { get; set; }
    }
}
