using Business.Shared.sms;
using Framework.SharedCore.UtilitiyFunctions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MySqlConnector;
using Servicenear.BussinessCore;
using Servicenear.BussinessCore.Implementations;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.BussinessCore.UtilitiyFunctions;
using Servicenear.StaffAPI.Utilities;
using System.Data;
using System.Data.SqlClient;


namespace Servicenear.StaffAPI
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;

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

            services.AddScoped<IStaffB, StaffB>();
            services.AddScoped<IPasswordB, PasswordB>();
            services.AddScoped<IWorkOrderB, WorkOrderB>();
            services.AddScoped<INotificationService, SmsService>();
            services.AddScoped<IUtilitesFunctions, UtilitesFunctions>();
            services.AddScoped<IWhatsAppApiB, WhatsAppApiB>();
            services.AddScoped<WhatsAppThirdPartyService>();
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
                    Title = "Servicenear Staff Apis",
                    Version = "Version_1.1.1.11(010402601)",
                    Description = "API Services For Servicenear User Related Functions",
                });
            });
            // Read the connection string from appsettings.
            string dbConnectionString = this.Configuration.GetConnectionString("AppConnection");

            services.AddTransient<IDbConnection>(sql => new SqlConnection(dbConnectionString));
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
            app.UseSwaggerUI(options => options.SwaggerEndpoint("/staff/swagger/v1/swagger.json", "Servicenear Staff Apis"));
#endif

            // app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "Servicenear Apis"));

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
