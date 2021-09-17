namespace IranianShop.Domain.SmsModels
{
    public class DesiredSmsRequest
    {
        public string SmsBody { get; set; }
        public string[] Mobiles { get; set; }
        public string SmsNumber { get; set; }
    }
}
