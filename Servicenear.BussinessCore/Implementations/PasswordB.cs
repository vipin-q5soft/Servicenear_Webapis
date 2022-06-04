using Framework.Shared;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Implementations
{
    public class PasswordB : IPasswordB
    {
        readonly IStaffB staff;
        readonly IUserRepository userRepo;
        readonly OnlineTransactionProcessing otp = new OnlineTransactionProcessing();

        public PasswordB(IStaffB staff, IUserRepository userRepo)
        {
            this.staff = staff;
            this.userRepo = userRepo;
        }

        public async Task<string> GenerateOtpUser(string phoneNumber)
        {
            var userId = await staff.UserExistsCheck(phoneNumber);
            if (userId < 1)
                throw new DomainException("User not found");

            return otp.GenerateOTP(phoneNumber);
        }

        public async Task<ResponseObj> ResetPassword(ResetPassword reset)
        {
            reset.Validate();
            OTPParam param = new OTPParam();
            param.PhoneNumber = reset.PhoneNumber;
            param.OTP = reset.Otp;
            
            var isValidOtp =await staff.CompareOTP(param);

            if (isValidOtp==GeneralDTO.FailedMessage)
                throw new DomainException("Invalid Otp");

            return await userRepo.ResetPassword(reset);
        }
    }
}
