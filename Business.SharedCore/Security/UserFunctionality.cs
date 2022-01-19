using Business.Shared.Serialization;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Business.Shared.Security
{
    /// <summary>
    /// Note* Only add enums at the end of each enum as it creates a number by default
    /// </summary>
    public enum UserFunctionality
    {
        //Feature Access
        Add_Job = 1,
        Edit_Job,

        View_Customer,
        Update_Customer,

        Add_Cost,
        Update_Cost,

        Payments,
        Ledgers,

        Add_User,
        List_User,

    }

    /// <summary>
    /// Note* Only add enums at the end of each enum as it creates a number by default
    /// </summary>
    public enum StatusFunctionality
    {
        Created = 1,
        Re_open,
        Duplicate,
        On_Collection_Route,
        Pending,
        In_progress,
        Out_service,
        On_hold,
        No_result,
        Service_completed,
        Return,
        Cancel,
        Completed,
        On_delivery_route,
        Received,
        Delivered,
        ShopReceived,
        SpareWaiting
    }

    public static class UserFunctionalityExtensions
    {
        public static string ToJson(this IDictionary<UserFunctionality, bool> functionalities)
        {
            if (functionalities == null) return null;
            var result = JsonConvert.SerializeObject(functionalities);
            return result;
        }

        public static string ToJson(this IDictionary<StatusFunctionality, bool> functionalities)
        {
            if (functionalities == null) return null;

            var result = JsonConvert.SerializeObject(functionalities);
            return result;
        }
    }
}
