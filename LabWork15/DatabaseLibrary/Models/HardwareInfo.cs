namespace ActivationApi
{
    public class HardwareInfo
    {
        public string Id { get; set; }
        public string Product { get; set; }
        public string HardwareId { get; set; }
        public string Edition { get; set; }
        public DateTime IssuedAt { get; set; }
        public object ExpiresAt { get; set; }
    }
}
