namespace IranianShop.Domain.SmsModels
{
    public class OTPRequest
    {
        public string Mobile { get; set; }
        public string SmsCode { get; set; }
        public int TemplateId { get; set; }
        public bool AddName { get; set; }
    }
}
