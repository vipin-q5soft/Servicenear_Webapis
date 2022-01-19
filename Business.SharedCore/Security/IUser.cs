using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Shared.Security
{
    public interface IUser
    {
        string UserID { get; set; }

        IDictionary<UserFunctionality, bool> Functionalities { get; }

        IDictionary<StatusFunctionality, bool> JobStatusPrivileges { get; }
    }

    static class UserAccessExtensions
    {
        public static bool Can(this IUser user, UserFunctionality func)
        {
            return user.Functionalities.Any(g => g.Key == func && g.Value == true);
        }
        public static void CheckAccess(this IUser user, UserFunctionality func)
        {
            if (!Can(user, func))
            {
                throw new ArgumentNullException(paramName: $"Access denied to '{func.ToString()}'");
            }
        }
    }
}
