using Framework.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class BranchIdParam
    {
        public int BranchId { get; set; }
        public int CreatedBy { get; set; }

        public void Validate()
        {


            if (BranchId < 1)
                throw new DomainException("Invalid branch id");
        }
    }
}
