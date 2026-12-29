using Shared.Events.Common;
using Shared.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Events
{
    public class OrderCreatedEvent: IEvent
    {
        public Guid OrderId { get; set; }
        public Guid BuyerId { get; set; }
        public List<OrderItemMessage> OrderItems { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
