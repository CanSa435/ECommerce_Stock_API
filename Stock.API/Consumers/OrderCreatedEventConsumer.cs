using MassTransit;
using MongoDB.Driver;
using Shared;
using Shared.Events;
using Shared.Messages;
using Stock.API.Service;

namespace Stock.API.Consumers
{
    public class OrderCreatedEventConsumer : IConsumer<OrderCreatedEvent>
    {
        private readonly MongoDBService _mongoDbService;
        private IMongoCollection<Models.Entities.Stock> _stockCollection;
        private readonly ISendEndpointProvider _sendEnpointProvider;
        private readonly IPublishEndpoint _publishEndpoint;
        public OrderCreatedEventConsumer(IMongoCollection<Models.Entities.Stock> stockCollection,MongoDBService mongoDBService, ISendEndpointProvider sendEndpoint,IPublishEndpoint publishEndpoint)
        {
            _stockCollection = stockCollection;
            _mongoDbService = mongoDBService;
            _sendEnpointProvider = sendEndpoint;
            _publishEndpoint = publishEndpoint;
        }

        public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
        {
            List<bool> stockResult = new();
            foreach(var orderItem in context.Message.OrderItems)
            {
               stockResult.Add((await _stockCollection.FindAsync(s => s.ProductId == orderItem.ProductId && s.Count >= orderItem.Count))
                    .Any());
            }
            if(stockResult.TrueForAll(sr => sr.Equals(true)))
            {
                //Gerekli Sipariş İşlemleri
                foreach(OrderItemMessage orderItem in context.Message.OrderItems)
                {
                    Stock.API.Models.Entities.Stock stock = await (await _stockCollection.FindAsync(s => s.ProductId == orderItem.ProductId)).FirstOrDefaultAsync();
                    stock.Count -= orderItem.Count;
                    await _stockCollection.FindOneAndReplaceAsync(s => s.ProductId == orderItem.ProductId,stock);
                }
                StockReservedEvent stockReservedEvent = new()
                {
                    BuyerID = context.Message.BuyerId,
                    OrderID = context.Message.OrderId,
                    TotalPrice = context.Message.TotalPrice
                };
                //Payment ...
                ISendEndpoint sendEndpoint = await _sendEnpointProvider.GetSendEndpoint(new Uri($"queue:{RabbitMQSettings.Payment_StockReservedEvent_Queue}"));
                await sendEndpoint.Send(stockReservedEvent);

                await Console.Out.WriteLineAsync("Stock İşlemleri Başarılı");
            }
            else
            {
                //Siparişin tutarsız/geçersiz olduğuna dair işlemler
                StockNotReservedEvent stockNotReservedEvent = new()
                {
                    BuyerId = context.Message.BuyerId,
                    OrderId = context.Message.OrderId,
                    Message = "..."
                };
                await _publishEndpoint.Publish(stockNotReservedEvent);
                await Console.Out.WriteLineAsync("Stock İşlemleri Başarısız");
                
            }
            Console.WriteLine(context.Message.OrderId + " - " + context.Message.BuyerId);
        }
    }
}
