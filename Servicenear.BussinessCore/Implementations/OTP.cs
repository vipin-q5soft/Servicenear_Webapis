using System;
using System.Linq;

namespace Servicenear.BussinessCore.Implementations
{
    /// <summary>
    /// TODO Need to accomadate Date for generating otp
    /// </summary>
    public class OnlineTransactionProcessing
    {

        public string GenerateOTP(string PhoneNumber)
        {
            return CreateOTP(PhoneNumber);

        }
        //Generate RandomNo
        public int GenerateRandomNo()
        {
            int _min = 1000;
            int _max = 9999;
            Random _rdm = new Random();
            return _rdm.Next(_min, _max);
        }

        private string CreateOTP(string PhoneNumber)
        {
            if (string.IsNullOrEmpty(PhoneNumber))
                throw new ArgumentNullException(nameof(PhoneNumber));

            char[] numbers = PhoneNumber.ToArray();

            if (numbers.Length < 10)
                throw new ArgumentException("Phone number is invalid to generate OTP");


            int f1 = Convert.ToInt32(numbers[0] * Convert.ToInt32(numbers[1])) * Convert.ToInt32(numbers[2]) * Convert.ToInt32(numbers[3]);
            int f2 = Convert.ToInt32(numbers[0] + Convert.ToInt32(numbers[1])) + Convert.ToInt32(numbers[4]) + Convert.ToInt32(numbers[5]);
            int f3 = Convert.ToInt32(numbers[6]) * Convert.ToInt32(numbers[7]) + Convert.ToInt32(numbers[8]) * Convert.ToInt32(numbers[9]);
            int f4 = Convert.ToInt32(numbers[4]) + Convert.ToInt32(numbers[5]) + Convert.ToInt32(numbers[8]) + Convert.ToInt32(numbers[9]);
            string OTP = f1.ToString().Substring(0, 1) + "" + f2.ToString().Substring(0, 1) + f3.ToString().Substring(0, 1) + f4.ToString().Substring(0, 1);

            return OTP;
        }

        public bool CompareOTP(string PhoneNumber, string OTP)
        {

            string generateOtp = CreateOTP(PhoneNumber);

            return generateOtp.Equals(OTP);

        }


    }
}
