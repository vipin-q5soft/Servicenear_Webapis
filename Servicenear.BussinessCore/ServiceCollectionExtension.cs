using Microsoft.Extensions.DependencyInjection;
using Servicenear.DataCore.Repository;
using Servicenear.DataCore.IRepository;
using MySql.Data.MySqlClient;

namespace Servicenear.BussinessCore
{
    public static class IServiceCollectionExtension
    {
        public static IServiceCollection AddRepositoryDependencies(this IServiceCollection services, string dbPath)
        {
            //Always use Transient for multi threading purpose
            services.AddTransient(typeof(IMbillRepository), typeof(MbillRepository));
            services.AddTransient(typeof(IWorkOrderRepository), typeof(WorkOrderRepository));
            services.AddTransient(typeof(IStaffRepository), typeof(StaffRepository));
            services.AddTransient(typeof(ISuperAdminRepository), typeof(SuperAdminRepository));
            services.AddTransient(typeof(IUserRepository), typeof(UserRepository));
            services.AddTransient(typeof(IBookingRepository), typeof(BookingRepository));
            services.AddTransient(typeof(IAccountRepositroy), typeof(AccountsRepository));
            services.AddTransient(typeof(ISMSCampaignRepository), typeof(SMSCampaignRepository));
            services.AddTransient(typeof(IReportsRepository), typeof(ReportsRepository));
            services.AddTransient(typeof(ISmsRepository), typeof(SmsRepository));
            if (!string.IsNullOrWhiteSpace(dbPath))
                services.AddTransient<IDeviceLogRepository>(x =>
                        new DeviceLogRepository(new MySqlConnection(dbPath)));

            return services;
        }
    }
}
