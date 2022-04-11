
using Framework.SharedCore.Serialization;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Servicenear.DataCore.IRepository;
using Servicenear.DataCore.Repository;
using Servicenear.ModelCore.Models;
using Servicenear.SuperadminAPI.DomainModels;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Servicenear.SuperadminAPI.App_Start
{
    public class MessageQueueConfig
    {
        public static IModel Channel { get; private set; }
        public static IConnection Connection { get; private set; }
        //const string ExchangeName = "Notifications";
        public const string WorkOrderCreated_Queue = "WorkOrderCreated";
        public const string WorkOrderUpdated_Queue = "WorkOrderUpdated";
        public const string SMSCampaign_Queue = "SMSCampaign";

        private static IConfiguration configuration;
        public MessageQueueConfig(IConfiguration _config)
        {
            configuration = _config;
        }

        //static List<string> RoutingKeys = new List<string>
        //{
        //    "WorkOrderCreated",
        //    "WorkOrderUpdated"
        //};

        const string Development = "amqp://ygkncsyz:0DdEO3we7iPufzrJq4z1I8UuwKLzgQIY@dinosaur.rmq.cloudamqp.com/ygkncsyz";
        //  const string Development = "amqp://lmksvvya:03LQbQx0TQKg3RxN_CgDotuRDtRreYOH@mustang.rmq.cloudamqp.com/lmksvvya";
        const string Production = "amqp://lmksvvya:03LQbQx0TQKg3RxN_CgDotuRDtRreYOH@mustang.rmq.cloudamqp.com/lmksvvya";

        public static void RegisterAndSubscribe()
        {
            var factory = new ConnectionFactory()
            {
#if DEBUG
                Uri = new Uri(Development),
#else
                Uri = new Uri(Production),
#endif

            };

            factory.RequestedHeartbeat = TimeSpan.FromMinutes(20);
            Connection = factory.CreateConnection("NotificationService");
            Channel = Connection.CreateModel();


            Channel.BasicQos(0, 1000, false);


            Channel.QueueDeclare(queue: WorkOrderCreated_Queue,
                   durable: true,
                   exclusive: false,
                   autoDelete: false,
                   arguments: null);

            Channel.QueueDeclare(queue: WorkOrderUpdated_Queue,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null);

            Channel.QueueDeclare(queue: SMSCampaign_Queue,
               durable: true,
               exclusive: false,
               autoDelete: false,
               arguments: null);

            var insertWorkOrderConsumer = new EventingBasicConsumer(Channel);
            var updateWorkOrderConsumer = new EventingBasicConsumer(Channel);
            var CampaignWorkOrderConsumer = new EventingBasicConsumer(Channel);


            insertWorkOrderConsumer.Received += InsertWorkOrderConsumer_Received;
            updateWorkOrderConsumer.Received += WorkOrderUpdated_Received;
            CampaignWorkOrderConsumer.Received += SMSCampaign_Received;

            Channel.BasicConsume(queue: WorkOrderCreated_Queue,
                                autoAck: false,
                                consumer: insertWorkOrderConsumer);
            Channel.BasicConsume(queue: WorkOrderUpdated_Queue,
                                 autoAck: false,
                                 consumer: updateWorkOrderConsumer);
            Channel.BasicConsume(queue: SMSCampaign_Queue,
                              autoAck: false,
                              consumer: CampaignWorkOrderConsumer);

        }



        #region Publish / Receive / Dispose
        public static void Publish(string routingKey, object body)
        {
            var byteBody = MemorySerializer.ObjectToByteArray(body);

            Channel.BasicPublish(exchange: "",
                    routingKey: routingKey, basicProperties: null,
                    body: byteBody);
        }

        public static void Dispose()
        {
            Channel.Close();
            Connection.Close();

        }

        private static async void InsertWorkOrderConsumer_Received(object sender, BasicDeliverEventArgs e)
        {
            var routingKey = e.RoutingKey;

            Debug.WriteLine(e.RoutingKey);
            Debug.WriteLine("Delivery tag:" + e.DeliveryTag + "Redeliver: +" + e.Redelivered);

            try
            {


                var message = MemorySerializer.Deserialize<InsertWorkOrderQueue>(e.Body.ToArray());
                await ProcessWorkOrderCreated(message);

                Channel.BasicAck(e.DeliveryTag, false);
            }
            catch (Exception exception)
            {
                Debug.WriteLine(exception);
                if (!e.Redelivered)
                    Channel.BasicNack(e.DeliveryTag, false, true);
            }
        }

        private async static void WorkOrderUpdated_Received(object sender, BasicDeliverEventArgs e)
        {
            var routingKey = e.RoutingKey;

            Debug.WriteLine(e.RoutingKey);
            Debug.WriteLine("Delivery tag:" + e.DeliveryTag + "Redeliver: +" + e.Redelivered);

            try
            {
                var updated = MemorySerializer.Deserialize<WorkOrderUpdatedQueue>(e.Body.ToArray());
                await ProcessWorkOrderUpdated(updated);

                Channel.BasicAck(e.DeliveryTag, false);
            }
            catch (Exception exception)
            {
                Debug.WriteLine(exception);
                if (!e.Redelivered)
                    Channel.BasicNack(e.DeliveryTag, false, true);
            }
        }

        private async static void SMSCampaign_Received(object sender, BasicDeliverEventArgs e)
        {
            var routingKey = e.RoutingKey;

            try
            {
                var updated = MemorySerializer.Deserialize<CampaignModel>(e.Body.ToArray());
                await ProcessMessageCampaign(updated);

                Channel.BasicAck(e.DeliveryTag, false);
            }
            catch (Exception exception)
            {
                Debug.WriteLine(exception);
                if (!e.Redelivered)
                    Channel.BasicNack(e.DeliveryTag, false, true);
            }
        }
        #endregion

        #region Process Order

        static string SqlConnection
        {
            get
            {
                return configuration.GetSection("ConnectionStrings").GetValue<string>("AppConnection");
            }
        }

        static string MessageDbSqlConnection
        {
            get
            {
                return configuration.GetSection("ConnectionStrings").GetValue<string>("MessageDb");
            }
        }

        static string CampaignDbSqlConnection
        {
            get
            {
                return configuration.GetSection("ConnectionStrings").GetValue<string>("CampaignDb");
            }
        }


        readonly static WorkOrderRepository repo = new WorkOrderRepository(SqlConnection);
        readonly static ISmsRepository smsRepo = new SmsRepository(MessageDbSqlConnection);
        readonly static ICampaignRepository campaignRepo = new CampaignRepository(CampaignDbSqlConnection);

        private static async Task ProcessWorkOrderCreated(InsertWorkOrderQueue order)
        {
            //NameValueCollection StatusMessages = ConfigurationManager.GetSection("StatusMessages")
            //                                                         as NameValueCollection;

            //bool ISMSSent = Convert.ToBoolean(ConfigurationManager.AppSettings["ISMSSent"]);
            var CustomerCare = await repo.GetBranchCustomerCare(order.BranchID);
            // bool IsSMS = await repo.GetIsSMSEnabled(order.BranchID);

            if (Convert.ToBoolean(CustomerCare.IsSMS))
            {

                string longUrl = GetLongUrl(order.PassCode);
                //  var ShortnUrl = await shortUrlService.ShortenUrl(longUrl);
                string CustomMessage = "";
                string SMSMessage = configuration.GetSection("AppSettings").GetValue<string>("Accepted"); 
                //if (order.BranchType == "Computer")
                //{
                //    CustomMessage = string.Format(StatusMessages["Type2Accepted"],
                //                           CustomerCare.BranchName, order.JobNumber,
                //                           CustomerCare.ContactNo, longUrl);
                //}
                //else
                //{

                CustomMessage = string.Format(SMSMessage,
                                             CustomerCare.BranchName, order.JobNumber,
                                             CustomerCare.ContactNo, longUrl);
                // }
                var savedSmsKey = await smsRepo.InsertSms(new SmsModel
                {
                    BranchId = order.BranchID,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true,
                    Sent = false,
                    Mobile = order.Mobile,
                    Message = CustomMessage,
                    JobNumber = order.JobNumber,
                });

                //  bool isUae = false;
                bool isSmsSent = false;
                var sms = new Sms(configuration);
                //if (isUae)
                //{
                //    isSmsSent = sms.SendSmsUAE(order.Mobile, CustomMessage, "Accepted");
                //}
                //else
                //{
                isSmsSent = sms.SendSms(order.Mobile, CustomMessage, "Accepted");
                //}


                await smsRepo.UpdateSmsSentStatus(savedSmsKey, isSmsSent);

            }
        }

        private static async Task ProcessWorkOrderUpdated(WorkOrderUpdatedQueue order)
        {
            // File.WriteAllText(ConfigurationManager.AppSettings["LogPath"].ToString()+DateTime.Now.ToString("ddMMyyyy")+".txt", "Update Queue Called");
            //NameValueCollection StatusMessages = ConfigurationManager.GetSection("StatusMessages")
            //                                                         as NameValueCollection;


            var CustomerCare = await repo.GetBranchCustomerCare(order.BranchID);
            // File.WriteAllText(ConfigurationManager.AppSettings["LogPath"].ToString() + DateTime.Now.ToString("ddMMyyyy")+".txt", "Customer Care -"+CustomerCare);
            if (Convert.ToBoolean(CustomerCare.IsSMS))
            {
                //   File.WriteAllText(ConfigurationManager.AppSettings["LogPath"].ToString() + DateTime.Now.ToString("ddMMyyyy")+".txt", "Customer Care SMS -True");
                string longUrl = GetLongUrl(order.PassCode);
                // var ShortnUrl = await shortUrlService.ShortenUrl(longUrl);

                //  File.WriteAllText(ConfigurationManager.AppSettings["LogPath"].ToString() + DateTime.Now.ToString("ddMMyyyy")+".txt", "Short Url-" + longUrl);
                string CustomMessage = "";
                string SMSMessage = configuration.GetSection("AppSettings").GetValue<string>(order.WorkStatus); 
                //if (order.BranchType == "Computer")
                //{
                //    CustomMessage = string.Format(StatusMessages["Type2" + order.WorkStatus],
                //                              CustomerCare.BranchName, order.JobNumber,
                //                              CustomerCare.ContactNo, longUrl);
                //}
                //else
                //{
                CustomMessage = string.Format(SMSMessage,
                                              CustomerCare.BranchName, order.JobNumber,
                                              CustomerCare.ContactNo, longUrl);
                //}
                //   File.WriteAllText(ConfigurationManager.AppSettings["LogPath"].ToString() + DateTime.Now.ToString("ddMMyyyy")+".txt", "Message -" + CustomMessage);
                var savedSmsKey = await smsRepo.InsertSms(new SmsModel
                {
                    BranchId = order.BranchID,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true,
                    Sent = false,
                    Mobile = order.Mobile,
                    Message = CustomMessage,
                    JobNumber = order.JobNumber,
                });


                var sms = new Sms(configuration);
                var isSmsSent = sms.SendSms(order.Mobile, CustomMessage, order.WorkStatus);
                //  File.WriteAllText(ConfigurationManager.AppSettings["LogPath"].ToString() + DateTime.Now.ToString("ddMMyyyy")+".txt", "send SMS Result" + isSmsSent);

                await smsRepo.UpdateSmsSentStatus(savedSmsKey, isSmsSent);

            }
        }

        private static async Task ProcessMessageCampaign(CampaignModel camp)
        {

            var sms = new Sms(configuration);
            SMSResponse response = sms.SendCampaignSms(camp.PhoneNumbers, camp.MessageDetails);
            //if(response.data.status!="")

            await campaignRepo.UpdateCampaignID(response.data, camp.CustomerIDs);
            int sentCount = camp.CustomerIDs.Split(',').Length;
            await campaignRepo.UpdateCampaignSendCount(camp.CampaignID, sentCount);

            //}
        }


        #endregion

        #region Private functions
        private static string GetLongUrl(string otp)
        {

            string ApplicationUrl = configuration.GetSection("AppSettings").GetValue<string>("ApplicationUrl"); 
            string LongUrl = ApplicationUrl + "?K=" + otp;
            return LongUrl;

        }
        #endregion

    }
}