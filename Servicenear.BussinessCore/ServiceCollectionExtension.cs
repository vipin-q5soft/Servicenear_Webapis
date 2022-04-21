using Microsoft.Extensions.DependencyInjection;

using Servicenear.DataCore.Repository;
using Servicenear.DataCore.IRepository;

namespace Servicenear.BussinessCore
{
    public static class IServiceCollectionExtension
    {
        public static IServiceCollection AddRepositoryDependencies(this IServiceCollection services)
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
            return services;
        }
    }
}
