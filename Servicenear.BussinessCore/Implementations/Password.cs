using Framework.Shared;
using Ecommerse.Buissiness.Interfaces;
using Ecommerse.Bussiness.Interfaces;
using Ecommerse.Data.Repository;
using Ecommerse.Model.Models;
using System.Threading.Tasks;

namespace Ecommerse.Bussiness.Implementations
{
    public class Password : IPassword
    {
     
        readonly IUserRepository userRepo;
        readonly OnlineTransactionProcessing otp = new OnlineTransactionProcessing();

        public Password( IUserRepository userRepo)
        {
         
            this.userRepo = userRepo;
        }

        public async Task<string> GenerateOtpUser(string phoneNumber)
        {
            var userId = await staff.UserExistsCheck(phoneNumber);
            if (userId < 1)
                throw new DomainException("User not found");

            return otp.GenerateOTP(phoneNumber);
        }

        public Task<ResponseObj> ResetPassword(ResetPassword reset)
        {
            reset.Validate();

            var isValidOtp = otp.CompareOTP(reset.PhoneNumber, reset.Otp);

            if (!isValidOtp)
                throw new DomainException("Invalid Otp");

            return userRepo.ResetPassword(reset);
        }
    }
}
