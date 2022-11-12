
using Framework.SharedCore.Serialization;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Servicenear.DataCore.IRepository;
using Servicenear.DataCore.Repository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Servicenear.UtilitesApi.App_Start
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
       // public const string SMSCampaign_Queue = "SMSCampaign";

        public MessageQueueConfig(IConfiguration config)
        {
            configuration = config;



        }

        const string Development = "amqps://qmukqdju:sLESdq8nugnJ-2eKOVxGOnYXnjffdi24@puffin.rmq2.cloudamqp.com/qmukqdju";
        const string Production = "amqps://vybiykvh:nXN6nQxK7d8dI7ND1Tzp8Yo8vM7L79cM@puffin.rmq2.cloudamqp.com/vybiykvh";

        public void Register()
        {
            var factory = new ConnectionFactory()
            {
#if DEBUG
                Uri = new Uri(Development),
#else
               Uri = new Uri(Production),
#endif

            };

#if !DEBUG
            factory.RequestedHeartbeat = TimeSpan.FromSeconds(20);

            Connection = factory.CreateConnection("UtilitiesService");
            Channel = Connection.CreateModel();
            //Channel.ExchangeDeclare(exchange: ExchangeName
            //    , type: ExchangeType.Direct, durable: true, autoDelete: false, arguments: null);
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
#endif

        }


#region Publish 
        public static void Publish(string routingKey, object body)
        {
            var byteBody = MemorySerializer.ObjectToByteArray(body);

            if (Connection.IsOpen)
            {
                IBasicProperties props = Channel.CreateBasicProperties();
                props.DeliveryMode = 2; //persistant
                props.Persistent = true;



                Channel.BasicPublish(exchange: "",
                        routingKey: routingKey, basicProperties: props,
                        body: byteBody);
            }
        }

        public static void Dispose()
        {
            Channel.Close();
            Connection.Close();

        }


#endregion





    }
}