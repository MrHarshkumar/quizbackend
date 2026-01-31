using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Quiz.Interface;
using Quiz.Service;

namespace Quiz.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RazorPay : ControllerBase
    {
        private readonly RazorPayService _razorpayService;

        public RazorPay(RazorPayService razorpayService)
        {
            _razorpayService = razorpayService;
        }

        // POST: api/payment/create-order
        [HttpPost("create-order")]
        public IActionResult CreateOrder( [FromBody] decimal amount)
        {

           
            var order = _razorpayService.CreateOrder();
            if (order != null)
            {
                return Ok(order);
            }

            // return BadRequest("Failed to create order.");
            return Ok(new {message="Something went wrong"});
        }

        // POST: api/payment/verify-payment
        [HttpPost("verify-payment")]
        public IActionResult VerifyPayment([FromBody] string paymentId)
        {
            var payment = _razorpayService.VerifyPayment(paymentId);
            if (payment != null)
            {
                
                return Ok(new{success=true,payment});
            }

            return BadRequest("Payment verification failed.");
            // return Ok(new {message="Payment verificaion is done"});
        }

        // POST: api/payment/payment-webhook
        // [HttpPost("payment-webhook")]
        // public async Task<IActionResult> PaymentWebhook([FromBody] string payload)
        // {
        //     // Example: Use a secret key for webhook signature validation
        //     string webhookSecret = "your-webhook-secret";
        //     return await _razorpayService.PaymentWebhook(webhookSecret);
        //     // return await _razorpayService.PaymentWebhookAsync(Request, webhookSecret);
        // }
    }
}