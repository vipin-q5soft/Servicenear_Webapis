using System.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Servicenear.BussinessCore;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.BussinessCore.Implementations;
using Servicenear.UtilitesApi.App_Start;
using System.Data.SqlClient;
using Business.Shared.sms;
using Servicenear.BussinessCore.UtilitiyFunctions;
using Framework.SharedCore.UtilitiyFunctions;
using Servicenear.BussinessCore.Interfaces.AI_Queries;
using Servicenear.BussinessCore.Implementations.AI_Queries;
using System;

namespace Servicenear.UtilitesApi
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
            //MessageQueueConfig msgConfig = new MessageQueueConfig(configuration);
            //msgConfig.Register();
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

            services.AddScoped<IMbillB, MbillB>();
            services.AddScoped<IWorkOrderB, WorkOrderB>();
            services.AddScoped<IStaffB, StaffB>();
            services.AddScoped<IBookingB, BookingB>();
            services.AddScoped<IPasswordB, PasswordB>();
            services.AddScoped<IAccountsB, AccountsB>();
            services.AddScoped<ISuperAdminB, SuperAdminB>();
            services.AddScoped<ISMSCampaignB, SMSCampaignB>();
            services.AddScoped<INotificationService, SmsService>();
            services.AddScoped<IReportB, ReportsB>();
            services.AddScoped<IDeviceLogB, DeviceLogB>();
            services.AddScoped<IUtilitesFunctions, UtilitesFunctions>();
            services.AddScoped<IWhatsAppApiB, WhatsAppApiB>();
            services.AddSingleton<IAISQLQueryGenerator, AiGenerator>(provider =>
            {
                var apiKey = Configuration["GeminiApi:Key"];

                if (string.IsNullOrWhiteSpace(apiKey))
                {
                    throw new InvalidOperationException("GEMINI_API_KEY is not set.");
                }

                return new AiGenerator(apiKey);
            });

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
                    Version = "Release_Version_1.0.1.8(1803202501)",
                    Description = "API Services For Servicenear Job Related Functions",
                });
            });
            // Read the connection string from appsettings.
            string dbConnectionString = this.Configuration.GetConnectionString("AppConnection");
            string mySqlDbConnectionString = this.Configuration.GetConnectionString("MySqlDb");
            //string MessageDbConnectionString = this.Configuration.GetConnectionString("MessageDb");
            //string CampaigndbConnectionString = this.Configuration.GetConnectionString("CampaignDB");

            services.AddTransient<IDbConnection>(sql => new SqlConnection(dbConnectionString));
            services.AddRepositoryDependencies(mySqlDbConnectionString);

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
            app.UseSwaggerUI(options => options.SwaggerEndpoint("/utilities/swagger/v1/swagger.json", "Servicenear Apis"));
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
