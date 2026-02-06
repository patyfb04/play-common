namespace Play.Common.Settings
{
    public class AzureServiceBusSettings
    {

        public string Host { get; set; } = "";           // e.g., internal ACA FQDN
        public int Port { get; set; } = 5672;            // 5672 (non‑TLS), 5671 (TLS)
        public string VHost { get; set; } = "/";         // default vhost
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public bool UseTls { get; set; } = false;

    }
}
