using System;
using System.Linq;

namespace Servicenear.ModelCore.Models
{
    [Serializable]
    public class InsertWorkOrderQueue
    {
        public string Mobile { get; set; }

        /// <summary>
        /// Passcode to navigate to the link
        /// </summary>
        public string PassCode { get; set; }

        /// <summary>
        /// Work order like QS1
        /// </summary>
        public string JobNumber { get; set; }

        public int BranchID { get; set; }

        public string BranchType { get; set; }

        private string CustomMessage { get; set; }
        public bool IsValid()
        {
            if (string.IsNullOrEmpty(Mobile) || string.IsNullOrEmpty(PassCode) || string.IsNullOrEmpty(BranchType)
                || string.IsNullOrEmpty(JobNumber) || BranchID < 1)
            {
                return false;
            }

            if (!IsValidPhoneNumber())
                return false;

            return true;

        }

        private bool IsValidPhoneNumber()
        {
            if (Mobile.Length < 10)
                return false;

            if (Mobile.Length > 13) //+919895070723
                return false;

            if (BlacklistedPhones.Contains(Mobile))
                return false;

            return true;

        }

        static string[] BlacklistedPhones = new string[]
        {
            "999999999999", "00000" ,"95442740644"
        };

        public override string ToString()
        {
            return "Job:" + JobNumber + "Mobile:" + Mobile;
        }
    }
}
