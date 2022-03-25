using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    /// <summary>
    /// TO hold the sent sms class
    /// </summary>
    public class SentSms
    {
        public long Id { get; set; }
        public string Mobile { get; set; }
        public string Message { get; set; }
        public DateTime CreatedOn { get; set; }
        /// <summary>
        /// Work Code in Db : Q521
        /// </summary>
        public string JobNumber { get; set; }
    }
}
