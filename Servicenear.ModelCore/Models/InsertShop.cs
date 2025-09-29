using Framework.Shared;

namespace Servicenear.ModelCore.Models
{
    public class InsertShop
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string ShopName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public int BranchID { get; set; }
        public string Place { get; set; }
        public string BranchCode { get; set; }
        public string SchoolCode { get; set; }
        public string SalesPOSUserID { get; set; }
        public int CreatedBy { get; set; }
        public string SalesPosId { get; set; } = "0"; // Default value for SalesPosId
        public void Validate()
        {
            if (string.IsNullOrEmpty(ShopName))
                throw new DomainException("Shop name is required");

            if (ID < 1)
                if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
                    throw new DomainException("Username and password is required");

            if (BranchID < 1)
                throw new DomainException("Invalid branch id");
        }

    }
}
