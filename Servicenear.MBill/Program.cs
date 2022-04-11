using Servicenear.MBillAPI;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace Servicenear.MBillAPI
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
                    webBuilder.UseUrls("http://localhost:4054");
                });
    }
}
