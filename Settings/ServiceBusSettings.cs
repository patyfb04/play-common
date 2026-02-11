using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Play.Common.Settings
{
    public class ServiceBusSettings
    {
        public string FullyQualifiedNamespace { get; init; } = string.Empty;
        public string QueueName { get; init; } = string.Empty;
        public string TopicName { get; init; } = string.Empty;
        public string SubscriptionName { get; init; } = string.Empty;

        public string ConnectionString { get; init; } = string.Empty;
        public bool UseManagedIdentity { get; init; } = false;
    }
}
