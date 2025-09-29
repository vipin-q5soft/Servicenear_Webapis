using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ConnectedDataParam :AppAuthParam
    {
        public int IncomingAppId { get; set; }
        public string ConnectedId { get; set; }
        public string ConnectedType { get; set; }
        public string ConnectedData { get; set; }
        public string UserID { get; set; }
        public string SellerUnique { get; set; }
    }
}
