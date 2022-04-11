using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Servicenear.SuperadminAPI.Utilities
{
    public class UtilitesFunctions
    {
        #region UtilityMethods
        public static string GetLongUrl(string otp, string ApplicationUrl)
        {


            string LongUrl = ApplicationUrl + "?K=" + otp;
            return LongUrl;

        }
        public static string CreateRandomPassword(int passwordLength)
        {
            string allowedChars = "AB0CD1EF2GH3IJ4KL5MN6OP7QR8ST9UVWXYZ";
            char[] chars = new char[passwordLength];
            Random rd = new Random();

            for (int i = 0; i < passwordLength; i++)
            {
                chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
            }

            return new string(chars);
        }
        #endregion
    }
}
