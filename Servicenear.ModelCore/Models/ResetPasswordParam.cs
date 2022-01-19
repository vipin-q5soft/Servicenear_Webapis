namespace Servicenear.ModelCore.Models
{
    public class ResetPasswordParam
    {
        public int UserId { get; set; }
        public string Password { get; set; }
        public int UpdatedBy { get; set; }
    }
}