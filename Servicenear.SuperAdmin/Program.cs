using Servicenear.SuperadminAPI;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace Servicenear.SuperadminAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                    webBuilder.UseUrls("http://localhost:4056");
                });
    }
}
/*FileUpload Controller
POST /api/FileUpload/UploadDeviceImage
GET   /api/FileUpload/GetRandomNumbers
MessageQController
GET  /api/MessageQ/GetRegisterClients
UserManagement Controller
POST /api/UserManagement/InsertUserWiseJobCost
POST /api/UserManagement/UpdateUserWiseJobCost
POST /api/UserManagement/GetUserWiseJobList
POST /api/UserManagement/GetUserWiseJobCost
POST /api/UserManagement/UpdateUserJobCost

WorkBooking Controller
POST /api/WorkBooking/SaveWorkOrderBooking
POST /api/WorkBooking/GetWorkBookings
POST /api/WorkBooking/GetWorkBookingsByID

*/
