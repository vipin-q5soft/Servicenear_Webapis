using Framework.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class NewCompanyModel
    {
       
        public string Name { get; set; }
        public string ShopName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public string Place { get; set; }
        public string BranchCode { get; set; }

        public void Validate()
        {
            if (string.IsNullOrEmpty(ShopName))
                throw new DomainException("Shop name is required");
            
        }
    }
}
