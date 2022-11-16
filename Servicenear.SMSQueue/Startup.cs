using System.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Servicenear.BussinessCore;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.BussinessCore.Implementations;
using MySqlConnector;
using System.Data.SqlClient;
using Servicenear.SMSQueue.App_Start;

namespace Servicenear.SMSQueue
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
            MessageQueueConfig msgConfig = new MessageQueueConfig(configuration);
            msgConfig.RegisterAndSubscribe();
        }
        public string ContentRoot { get; }
        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddCors(c => c.AddPolicy("All", h => h.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));
         

            services.AddControllers().AddNewtonsoftJson(x =>
            {
                x.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
                x.UseMemberCasing();

            });
         
            services.AddMemoryCache();

            //Inject services here
            services.AddScoped<ISMSB, SMSB>();
            services.AddScoped<IMbillB, MbillB>(); 
            services.AddScoped<IWorkOrderB, WorkOrderB>();
 
            services.AddScoped<IStaffB, StaffB>();
            services.AddScoped<IBookingB, BookingB>();
            services.AddScoped<IPasswordB, PasswordB>();
            services.AddScoped<IAccountsB, AccountsB>();
            services.AddScoped<ISuperAdminB, SuperAdminB>();
            services.AddScoped<ISMSCampaignB, SMSCampaignB>();

            //services.AddSwaggerGen(c =>
            //{
            //    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Ecommerse", Version = "v1", });
            //    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            //    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            //    c.IncludeXmlComments(xmlPath);

            //});

            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "Servicenear Apis",
                    Version = "v1",
                    Description = "API Services For Servicenear Job Related Functions",
                });
            });
            // Read the connection string from appsettings.
           // string dbConnectionString = this.Configuration.GetConnectionString("AppConnection");
            string MessageDbConnectionString = this.Configuration.GetConnectionString("MessageDb");
            //string CampaigndbConnectionString = this.Configuration.GetConnectionString("CampaignDB");

             services.AddTransient<IDbConnection>(sql => new SqlConnection(MessageDbConnectionString));
            //.AddTransient<IDbConnection>(sql => new SqlConnection(CampaigndbConnectionString))
           // services.AddTransient<IDbConnection>(sql => new SqlConnection(CampaigndbConnectionString));
            services.AddRepositoryDependencies("");

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
              
            }
            app.UseSwagger();
       

#if DEBUG
            app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "Servicenear Apis"));
#else
            app.UseSwaggerUI(options => options.SwaggerEndpoint("/notifications/swagger/v1/swagger.json", "Servicenear Superadmin Apis"));
#endif
            app.UseRouting();

       
             app.UseCors("All");
      
            app.UseAuthorization();
           
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapDefaultControllerRoute();
            });

        }
    }
}
