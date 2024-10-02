using System;

namespace Servicenear.ModelCore.Subscription
{
    public class BranchSubscriptionDto
    {
        public int ID { get; set; }
        public int BranchId { get; set; }
        public int BzId { get; set; }
        public int FeatureId { get; set; }
        public DateTime? ValidityTill { get; set; }
        public DateTime CreatedDatetime { get; set; }
        public DateTime UpdatedDatetime { get; set; }
        public bool IsActive { get; set; }
    }

}