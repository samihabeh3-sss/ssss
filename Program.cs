using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace neworderevent
{
    internal class Program
    {
        public class OrderEventArgs : EventArgs
        {
            public int OrderID { get; }
            public int OrderTotalPrice { get; }
            public string ClientEmail { get; }

            public OrderEventArgs(int OrderID, int OrderTotalPrice, string ClientEmail)
            {
                this.OrderID = OrderID;
                this.OrderTotalPrice = OrderTotalPrice;
                this.ClientEmail = ClientEmail;
            }
        }
        public class Order
        {
            public event EventHandler<OrderEventArgs> OnOrderCreated;
            public void Create(int OrderID,int OrderTotalPrice,string ClientEmail)
            {
                Console.WriteLine("New Order created; now will notify eveyone by raising the event.\n");
                if(OnOrderCreated != null)
                {
                    OnOrderCreated(this,new OrderEventArgs(OrderID,OrderTotalPrice,ClientEmail));
                }
            }
        }
        public class EmailService
        {
            public void Subscriber(Order order)
            {
                order.OnOrderCreated += HandleNewOrder;
            }
            public void UnSubscribe(Order order)
            {
                order.OnOrderCreated -= HandleNewOrder;
            }
            public void HandleNewOrder(object sender, OrderEventArgs e)
            {
                Console.WriteLine($"---------------Email Service-------------------");
                Console.WriteLine($"Email Service Object Received a new order event");
                Console.WriteLine($"Order ID:{e.OrderID}");
                Console.WriteLine($"Order Price:{e.OrderTotalPrice}");
                Console.WriteLine($"Client Email::{e.ClientEmail}");
                Console.WriteLine();
            }
        }
        public class SMSService
        {
            public void Subscriber(Order order)
            {
                order.OnOrderCreated += HandleNewOrder;
            }
            public void UnSubscribe(Order order)
            {
                order.OnOrderCreated -= HandleNewOrder;
            }
            public void HandleNewOrder(Object sender, OrderEventArgs e)
            {
                Console.WriteLine($"----------------SMS Service-----------------");
                Console.WriteLine($"SMS Service Object Received a new order event");
                Console.WriteLine($"Order ID:{e.OrderID}");
                Console.WriteLine($"Order Total Price:{e.OrderTotalPrice}");
                Console.WriteLine($"Client Email:{e.ClientEmail}");
                Console.WriteLine();
            }
        }
        public class ShippingService
        {
            public void Subscriber(Order order)
            {
                order.OnOrderCreated += HandleNewOrder;
            }
            public void Unsubscribe(Order order)
            {
                order.OnOrderCreated -= HandleNewOrder;
            }
            public void HandleNewOrder(object sender,OrderEventArgs e)
            {
                Console.WriteLine($"----------------Shipping Service-------------");
                Console.WriteLine($"Shipping Service Object Received a new order event");
                Console.WriteLine($"Order ID:{e.OrderID}");
                Console.WriteLine($"Order Total Price:{e.OrderTotalPrice}");
                Console.WriteLine($"Client Email:{e.ClientEmail}");
                Console.WriteLine();
            }
        }
        static void Main(string[] args)
        {
            var order=new Order();
            EmailService emailService = new EmailService();
            SMSService smsService = new SMSService();
            ShippingService shippingService = new ShippingService();
            emailService.Subscriber(order);
            smsService.Subscriber(order);
            shippingService.Subscriber(order);
            shippingService.Unsubscribe(order);
            order.Create(1, 456, "samihabeh3@gmail.com");
        }
    }
}
