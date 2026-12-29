using Shared.Events.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Events
{
    public class StockNotReservedEvent : IEvent
    {
        public Guid BuyerId { get; set; }
        public Guid OrderId { get; set; }
        public string Message { get; set; }
    }
}
