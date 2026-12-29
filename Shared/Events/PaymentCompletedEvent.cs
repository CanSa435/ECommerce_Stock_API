using Shared.Events.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Events
{
    public class PaymentCompletedEvent : IEvent
    {
        public Guid OrderId { get; set; }
    }
}
