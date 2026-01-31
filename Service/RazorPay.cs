using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Quiz.Interface;
using Razorpay.Api;
using Newtonsoft.Json;
using System.Text.Json;
using Quiz.DTO;
namespace Quiz.Service
{
    public class RazorPayService
    {
        private readonly RazorpayClient _razorpayClient;

        public RazorPayService()
        {
            // Here make sure that 0 and O may be problem Here I am using 0 zero
            _razorpayClient = new RazorpayClient("rzp_test_sPQb0gq3sjyADP", "m0zR2y3LCoilVQQyZvnqvDix");
        }

        public OrderDto CreateOrder(string currency = "INR")
        {
            try
            {
                var options = new Dictionary<string, object>
        {
            { "amount", 50 * 100 },  // Convert amount to paise
            { "currency", currency },
            { "receipt", Guid.NewGuid().ToString() },  // Optional receipt ID
            { "payment_capture", 1 }  // Automatically capture payment
        };

                // Log the options being sent to the Razorpay API

                // Call the Razorpay API to create the order
                var response = _razorpayClient.Order.Create(options);

                // Log the raw response to see what the Razorpay API is returning
                Console.WriteLine("Raw API Response: ");
                string jsonResponse = JsonConvert.SerializeObject(response);
                Console.WriteLine(jsonResponse);
                // Check the status of the response
                if (response != null && response["status"].ToString() == "created")
                {
                    // If the order was successfully created, return the order object
                    Console.WriteLine("Order created successfully");
                    // Console.WriteLine(typeof(response.Attributes));
                    Console.WriteLine(response.Attributes);
                    var attributes = response["Attributes"];

                    OrderDto orderDto = JsonConvert.DeserializeObject<OrderDto>(response.Attributes.ToString());

                    Console.WriteLine("Here is the ans");
                    Console.WriteLine(orderDto);


                    return orderDto ;
                }
                else
                {
                    Console.WriteLine("Failed to create order. Response status: " + response?["status"]);
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error creating order: " + ex.Message);
                return null;
            }
        }

        public Payment VerifyPayment(string paymentId)
        {
            try
            {
                var payment = _razorpayClient.Payment.Fetch("pay_PYvJqTmhBe7z5I");
                // pay_PYvJqTmhBe7z5I
                string jsonResponse = JsonConvert.SerializeObject(payment);
                Console.WriteLine("This is payment inforamtion");
                Console.WriteLine(jsonResponse);
                if (payment["status"].ToString() == "captured")
                {
                   
                    return payment;
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error verifying payment: " + ex.Message);
                return null;
            }
        }
    }


}