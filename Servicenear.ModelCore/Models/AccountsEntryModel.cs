using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class AccountsEntryModel
    {
        public int ID { get; set; }
        public int LedgerID { get; set; }
        public string LedgerName { get; set; }
        public string Type { get; set; }
        public DateTime Date { get; set; }
        public decimal Credit { get; set; }
        public decimal Debit { get; set; }
        public string Narrattion { get; set; }
        public int InVoiceID { get; set; }
        public int FromID { get; set; }
        public string FromType { get; set; }
        public int ToID { get; set; }
        public string ToType { get; set; }
        public int BranchID { get; set; }
    }
}
