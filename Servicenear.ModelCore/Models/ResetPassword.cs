using Framework.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class ResetPassword
    {
        public string PhoneNumber { get; set; }
        public string Otp { get; set; }
        public string Password { get; set; }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Otp) || string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(PhoneNumber))
            {
                throw new DomainException("Otp or password or PhoneNumber is empty");
            }
        }
    }
}
