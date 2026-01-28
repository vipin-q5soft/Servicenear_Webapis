namespace Servicenear.ModelCore.Models
{
    public class SearchParms : Paging
    {

        public int ShopID { get; set; }

        public string KeyWord { get; set; }
        public string StatusType { get; set; }
        public string IsDateChecked { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string BranchID { get; set; }
        public int CreatedUser { get; set; }
        public bool CombineAssignedUserWithSearch { get; set; } = false;
        public int AssignedUser { get; set; }

        public string PaymentType { get; set; }

        public string FilterByReminderDate { get; set; }
        public string IsSentReminder { get; set; }
        public string BranchName { get; set; }
        public string ShopName { get; set; }
        public string StaffName { get; set; }
        public new void FixUp()
        {
            base.FixUp();
        }
        public bool IsShop { get; set; }
        public string UserAvailableStatuses { get; set; }
        public string StatusListForFilter { get; set; }
        public string CustomerType { get; set; }
        public string DateType { get; set; } = "CreatedOn";
        public bool SortForStatusOrder { get; set; } = false;
    }
}
