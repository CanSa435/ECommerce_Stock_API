using MassTransit;
using Shared.Events;

namespace Payment.API.Consumers
{
    public class StockReservedEventConsumer : IConsumer<StockReservedEvent>
    {
        readonly IPublishEndpoint _publishEndpoint;

        public StockReservedEventConsumer(IPublishEndpoint publishEndpoint)
        {
            _publishEndpoint = publishEndpoint;
        }

        public async Task Consume(ConsumeContext<StockReservedEvent> context)
        {
            //Ödeme İşlemleri
            if (true)
            {
                //Ödemenin Başarıyla tamamlandığı
                PaymentCompletedEvent paymentCompletedEvent = new()
                {
                    OrderId = context.Message.OrderID,

                };
                await _publishEndpoint.Publish(paymentCompletedEvent);
                Console.WriteLine("Ödeme Başarılı ");
            }
            else
            {
                //Ödemede sıkıntı olduğunu
                PaymentFailedEvent paymentFailedEvent = new()
                {
                    OrderId = context.Message.OrderID,
                    Message = "Bakiye Yetersiz"
                };
                await _publishEndpoint.Publish(paymentFailedEvent);
                Console.WriteLine("Ödeme Başarısız");
            }
        }
    }
}
 