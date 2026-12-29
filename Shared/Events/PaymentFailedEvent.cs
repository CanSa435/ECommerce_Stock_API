using Shared.Events.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Events
{
    public class PaymentFailedEvent : IEvent
    {
        public Guid OrderId { get; set; }
        public string Message { get; set; }   
    }
}
