
using Business.Shared.sms;
using Framework.SharedCore.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MySqlX.XDevAPI.Common;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Servicenear.DataCore.IRepository;
using Servicenear.DataCore.Repository;
using Servicenear.ModelCore.Models;

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Net;
using System.Threading.Tasks;

namespace Servicenear.SMSQueue.App_Start
{
    public class MessageQueueConfig
    {
        public static IModel Channel { get; set; }

        public static IConfiguration configuration { get; set; }
        public static IConnection Connection { get; private set; }
        //const string ExchangeName = "Notifications";
        public const string WorkOrderCreated_Queue = "WorkOrderCreated";
        public const string WorkOrderUpdated_Queue = "WorkOrderUpdated";
        public const string GReviewMessage_Queue = "GReviewMessage";
        public const string SMSCampaign_Queue = "SMSCampaign";
        private static string AppConnection = "";
        private static string MessageDbSqlConnection = "";
        private static string CampaignDbSqlConnection = "";
        private static WorkOrderRepository repo;
        private static ISmsRepository smsRepo;
        private static ICampaignRepository campaignRepo;
        private static INotificationService smsService;
        public MessageQueueConfig(IConfiguration config)
        {
            configuration = config;
            AppConnection = configuration.GetSection("ConnectionStrings").GetValue<string>("AppConnection");
            MessageDbSqlConnection = configuration.GetSection("ConnectionStrings").GetValue<string>("MessageDb");
            CampaignDbSqlConnection = configuration.GetSection("ConnectionStrings").GetValue<string>("CampaignDb");
            repo = new WorkOrderRepository(new SqlConnection(AppConnection));
            smsRepo = new SmsRepository(new SqlConnection(MessageDbSqlConnection));
            campaignRepo = new CampaignRepository(new SqlConnection(CampaignDbSqlConnection));
            smsService = new SmsService();
        }


        const string Development = "amqps://qmukqdju:sLESdq8nugnJ-2eKOVxGOnYXnjffdi24@puffin.rmq2.cloudamqp.com/qmukqdju";
        const string Production = "amqps://vybiykvh:nXN6nQxK7d8dI7ND1Tzp8Yo8vM7L79cM@puffin.rmq2.cloudamqp.com/vybiykvh";


        public void RegisterAndSubscribe()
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
            Dictionary<string, object> args = new Dictionary<string, object>()
            {{ "x-queue-type", "quorum" }};
            Channel.QueueDeclare(queue: WorkOrderCreated_Queue,
                   durable: true,
                   exclusive: false,
                   autoDelete: false,

                   arguments: args);

            Channel.QueueDeclare(queue: WorkOrderUpdated_Queue,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: args);

            Channel.QueueDeclare(queue: GReviewMessage_Queue,
                   durable: true,
                   exclusive: false,
                   autoDelete: false,
                   arguments: args);
            //Channel.QueueDeclare(queue: SMSCampaign_Queue,
            //   durable: true,
            //   exclusive: false,
            //   autoDelete: false,
            //   arguments: null);

            var insertWorkOrderConsumer = new EventingBasicConsumer(Channel);
            var updateWorkOrderConsumer = new EventingBasicConsumer(Channel);
            var gReviewMessageConsumer = new EventingBasicConsumer(Channel);
            //var CampaignWorkOrderConsumer = new EventingBasicConsumer(Channel);


            insertWorkOrderConsumer.Received += InsertWorkOrderConsumer_Received;
            updateWorkOrderConsumer.Received += WorkOrderUpdated_Received;
            gReviewMessageConsumer.Received += gReviewMessage_Received;
            //CampaignWorkOrderConsumer.Received += SMSCampaign_Received;

            Channel.BasicConsume(queue: WorkOrderCreated_Queue,
                                autoAck: false,
                                consumer: insertWorkOrderConsumer);
            Channel.BasicConsume(queue: WorkOrderUpdated_Queue,
                                 autoAck: false,
                                 consumer: updateWorkOrderConsumer);
            Channel.BasicConsume(queue: GReviewMessage_Queue,
                                 autoAck: false,
                                 consumer: gReviewMessageConsumer);
            //Channel.BasicConsume(queue: SMSCampaign_Queue,
            //                  autoAck: false,
            //                  consumer: CampaignWorkOrderConsumer);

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
            //catch (System.Net.WebException webException)
            //{
            //    if (webException.Status == WebExceptionStatus.ProtocolError)
            //    {
            //        var statusCode = ((HttpWebResponse)webException.Response).StatusCode;
            //        if(statusCode == HttpStatusCode.NotAcceptable)
            //        {
            //            Channel.BasicNack(e.DeliveryTag, false,false);
            //        }
            //    }
            //}
            catch (Exception exception)
            {
                Debug.WriteLine(exception);
                if (!e.Redelivered)
                    Channel.BasicNack(e.DeliveryTag, false, true);
                else
                    Channel.BasicNack(e.DeliveryTag, false, false);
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
                else
                    Channel.BasicNack(e.DeliveryTag, false, false);
            }
        }


        private async static void gReviewMessage_Received(object sender, BasicDeliverEventArgs e)
        {
            var routingKey = e.RoutingKey;

            Debug.WriteLine(e.RoutingKey);
            Debug.WriteLine("gReviewMessage tag:" + e.DeliveryTag + "Redeliver: +" + e.Redelivered);

            try
            {
                var parms = MemorySerializer.Deserialize<GReviewParams>(e.Body.ToArray());
                await GReviewMessageSend(parms);

                Channel.BasicAck(e.DeliveryTag, false);
            }
            catch (Exception exception)
            {
                Debug.WriteLine(exception);
                if (!e.Redelivered)
                    Channel.BasicNack(e.DeliveryTag, false, true);
                else
                    Channel.BasicNack(e.DeliveryTag, false, false);
            }
        }

        //private async static void SMSCampaign_Received(object sender, BasicDeliverEventArgs e)
        //{
        //    var routingKey = e.RoutingKey;

        //    try
        //    {
        //        var updated = MemorySerializer.Deserialize<CampaignModel>(e.Body.ToArray());
        //        await ProcessMessageCampaign(updated);

        //        Channel.BasicAck(e.DeliveryTag, false);
        //    }
        //    catch (Exception exception)
        //    {
        //        Debug.WriteLine(exception);
        //        if (!e.Redelivered)
        //            Channel.BasicNack(e.DeliveryTag, false, true);
        //    }
        //}
        #endregion

        #region Process Order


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
                string AcceptedTemplate = configuration.GetSection("AppSettings").GetValue<string>("AcceptedTemplate");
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
                                            CustomerCare.ContactNo, order.PassCode);
                //CustomMessage = string.Format(SMSMessage,
                //                             CustomerCare.BranchName, order.JobNumber,
                //                             CustomerCare.ContactNo, longUrl);
                //// }
                var savedSmsKey = await smsRepo.InsertSms(new SmsModel
                {
                    BranchId = order.BranchID,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true,
                    Sent = false,
                    Mobile = order.Mobile,
                    Message = CustomMessage,
                    JobNumber = order.JobNumber,
                    MessageType = "Create Order"
                });

                //  bool isUae = false;
                bool isSmsSent = false;
                // var sms = new Sms(configuration);
                //if (isUae)
                //{
                //    isSmsSent = sms.SendSmsUAE(order.Mobile, CustomMessage, "Accepted");
                //}
                //else
                //{
                //Is valid indian number sent sms
                if (IsValidIndianNumber(order.Mobile))
                {


                    isSmsSent = smsService.NotifySMS(order.Mobile, CustomMessage, AcceptedTemplate, 1);
                    try
                    {
                        repo.SaveSMSLog(Convert.ToInt32(order.BranchID), order.Mobile, CustomMessage, true, order.JobNumber, "Create Order - Queue");

                    }
                    catch (Exception ex) { }
                    //}


                    await smsRepo.UpdateSmsSentStatus(savedSmsKey, isSmsSent);
                }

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
                                              CustomerCare.ContactNo, order.PassCode);
                //CustomMessage = string.Format(SMSMessage,
                //                        CustomerCare.BranchName, order.JobNumber,
                //                        CustomerCare.ContactNo, longUrl);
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
                    MessageType = "Update Order"
                });


                string TemplateId = configuration.GetSection("AppSettings").GetValue<string>(order.WorkStatus + "Template");
                //Is valid indian number sent sms
                if (IsValidIndianNumber(order.Mobile))
                {
                    var isSmsSent = smsService.NotifySMS(order.Mobile, CustomMessage, TemplateId, 1);
                    try
                    {
                        repo.SaveSMSLog(Convert.ToInt32(order.BranchID), order.Mobile, CustomMessage, true, order.JobNumber, "Update Order - Queue");
                    }
                    catch (Exception ex) { }
                    //  File.WriteAllText(ConfigurationManager.AppSettings["LogPath"].ToString() + DateTime.Now.ToString("ddMMyyyy")+".txt", "send SMS Result" + isSmsSent);

                    await smsRepo.UpdateSmsSentStatus(savedSmsKey, isSmsSent);
                }

            }
        }

        private static async Task GReviewMessageSend(GReviewParams parms)
        {
            string CustomMessage = "";
            string SMSMessage = configuration.GetSection("AppSettings").GetValue<string>("GReviewMessage");
            string GReviewMessageTemplate = configuration.GetSection("AppSettings").GetValue<string>("GReviewMessageTemplate");
            GReviewParam ReviewParam = JsonConvert.DeserializeObject<GReviewParam>(parms.ReviewConfig);
            CustomMessage = string.Format(SMSMessage,
                                          parms.CustomerName, ReviewParam.BranchName,
                                          ReviewParam.GReviewApi, ReviewParam.BranchAddress, ReviewParam.BranchContact);

            var savedSmsKey = await smsRepo.InsertSms(new SmsModel
            {
                BranchId = parms.BranchId,
                CreatedOn = DateTime.UtcNow,
                IsActive = true,
                Sent = false,
                Mobile = parms.CustomerMobile,
                Message = CustomMessage,
                JobNumber = parms.JobNumber,
                MessageType = "Google Review"
            });


            //Is valid indian number sent sms
            if (IsValidIndianNumber(parms.CustomerMobile))
            {
                var isSmsSent = smsService.NotifySMS(parms.CustomerMobile, CustomMessage, GReviewMessageTemplate, 2);
                try
                {
                    repo.SaveSMSLog(Convert.ToInt32(parms.BranchId), parms.CustomerMobile, CustomMessage, true, parms.JobNumber, "Google Review - Queue");
                }
                catch (Exception ex) { }
                await smsRepo.UpdateSmsSentStatus(savedSmsKey, isSmsSent);
            }


        }

        //private static async Task ProcessMessageCampaign(CampaignModel camp)
        //{

        //    var sms = new Sms(configuration);
        //    SMSResponse response = sms.SendCampaignSms(camp.PhoneNumbers, camp.MessageDetails);
        //    //if(response.data.status!="")

        //    await campaignRepo.UpdateCampaignID(response.data, camp.CustomerIDs);
        //    int sentCount = camp.CustomerIDs.Split(',').Length;
        //    await campaignRepo.UpdateCampaignSendCount(camp.CampaignID, sentCount);

        //    //}
        //}


        #endregion

        #region Private functions
        private static string GetLongUrl(string otp)
        {

            string ApplicationUrl = configuration.GetSection("AppSettings").GetValue<string>("ApplicationUrl");
            string LongUrl = ApplicationUrl + "/?" + otp;
            return LongUrl;

        }

        /// <summary>
        /// We are only sending sms to India so we send check number is 10 digit
        /// We are not considering +91 and 91 scenarios 
        /// 
        /// Valid number is 9895070723
        /// Invalid number is 09895070723
        /// Invalid number is +919895070723
        /// </summary>
        /// <param name="mobileNumber"></param>
        /// <returns></returns>
        private static bool IsValidIndianNumber(string mobileNumber)
        {
            return mobileNumber?.Length == 10;
        }
        #endregion

    }
}