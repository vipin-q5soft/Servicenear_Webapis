using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Servicenear.ModelCore.Models
{
   public class TopModelforServicesParam
    {
        public DateTime startdate { get; set; }
        public DateTime enddate { get; set; }

        public void Validate()
        {
            
            /*if (DateTime.Parse(startdate))
                throw new ValidationException(nameof(startdate));
            if (string.IsNullOrEmpty(Type))
                throw new ValidationException(nameof(Type));
            if (CreatedBy == 0)
                throw new ValidationException(nameof(CreatedBy));*/
        }
    }
}
