
using Framework.SharedCore.Serialization;
using RabbitMQ.Client;
using System;

namespace Servicenear.UtilitesApi.App_Start
{
    public class MessageQueueConfig
    {
        public static IModel Channel { get; private set; }
        public static IConnection Connection { get; private set; }
        //const string ExchangeName = "Notifications";
        public const string WorkOrderCreated_Queue = "WorkOrderCreated";
        public const string WorkOrderUpdated_Queue = "WorkOrderUpdated";

        const string Development = "amqp://ygkncsyz:0DdEO3we7iPufzrJq4z1I8UuwKLzgQIY@dinosaur.rmq.cloudamqp.com/ygkncsyz";
        const string Production = "amqp://lmksvvya:03LQbQx0TQKg3RxN_CgDotuRDtRreYOH@mustang.rmq.cloudamqp.com/lmksvvya";

//        public static void Register()
//        {
//            var factory = new ConnectionFactory()
//            {
//#if DEBUG
//                Uri = new Uri(Production),
//#else
//                        Uri = new Uri(Production),
//#endif

//            };

//            factory.RequestedHeartbeat = 20;

//            Connection = factory.CreateConnection("UtilitiesService");
//            Channel = Connection.CreateModel();
//            //Channel.ExchangeDeclare(exchange: ExchangeName
//            //    , type: ExchangeType.Direct, durable: true, autoDelete: false, arguments: null);

//            Channel.QueueDeclare(queue: WorkOrderCreated_Queue,
//                    durable: true,
//                    exclusive: false,
//                    autoDelete: false,
//                    arguments: null);

//            Channel.QueueDeclare(queue: WorkOrderUpdated_Queue,
//                    durable: true,
//                    exclusive: false,
//                    autoDelete: false,
//                    arguments: null);

//        }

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

    }
}