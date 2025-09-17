using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TumorDetector.Application.Dtos.PaymentDtos;
using TumorDetector.Core.Entities;
using Stripe.Checkout;

namespace TumorDetector.Application.IServices
{
   public interface IPaymentService
    {
        Task<Session> CreatePaymentSession(PaymentDto paymentDto, string thisApiUrl);
        Task<PaymentOrderResponse> PaymentOrderService(PaymentDto paymentDto, string referer, string thisApiUrl);

    }
}
