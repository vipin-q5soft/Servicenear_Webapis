using System;

namespace Servicenear.ModelCore.Models
{
    public class SmsModel
    {
        public long Id { get; set; }
        public string Mobile { get; set; }
        public string Message { get; set; }
        public bool Sent { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public int BranchId { get; set; }
        public string MessageType { get; set; }
        /// <summary>
        /// Work Code in Db : Q521
        /// </summary>
        public string JobNumber { get; set; }

        public void Validate()
        {
            if (string.IsNullOrEmpty(Mobile))
                throw new ArgumentNullException(nameof(Mobile));

            if (string.IsNullOrEmpty(Message))
                throw new ArgumentNullException(nameof(Message));

            if (BranchId < 1)
                throw new ArgumentNullException(nameof(BranchId));

            if (string.IsNullOrEmpty(JobNumber))
            {
                throw new ArgumentNullException(nameof(JobNumber));

            }
        }
    }
}
