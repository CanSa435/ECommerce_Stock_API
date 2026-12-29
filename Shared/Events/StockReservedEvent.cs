using Shared.Events.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Events
{
    public class StockReservedEvent : IEvent
    {
        public Guid BuyerID { get; set; }
        public Guid OrderID { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
