using System;

namespace IranianShop.Domain.GoogleReCAPTCHA
{
    public class GoogleReCAPTCHAResponse
    {
        public bool Success { get; set; }
        public double Score { get; set; }
        public string Action { get; set; }
        public DateTime Challenge_ts { get; set; }
        public string HostName { get; set; }
    }
}
