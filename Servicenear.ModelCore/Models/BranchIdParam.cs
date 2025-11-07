using Framework.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    /// <summary>
    /// Represents the parameters required for operations related to a specific branch.
    /// </summary>
    /// <remarks>This class encapsulates the branch identifier, the user who created the operation,  and a
    /// collection of user identifiers associated with the branch. It also provides  a method to validate the branch
    /// identifier.</remarks>
    public class BranchIdParam
    {
        public int BranchId { get; set; }
        public int CreatedBy { get; set; }
      
        /// <summary>
        /// Validates the current state of the object.
        /// </summary>
        /// <remarks>Ensures that the <see cref="BranchId"/> property is valid. If the validation fails,
        /// an exception is thrown.</remarks>
        /// <exception cref="DomainException">Thrown if the <see cref="BranchId"/> property is less than 1.</exception>
        public void Validate()
        {


            if (BranchId < 1)
                throw new DomainException("Invalid branch id");
        }
    }
}
