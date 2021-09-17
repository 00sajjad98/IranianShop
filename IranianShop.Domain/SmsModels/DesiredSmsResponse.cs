using System.Collections.Generic;

namespace IranianShop.Domain.SmsModels
{
    public class DesiredSmsResponse
    {
        public int SuccessCount { get; set; }
        public bool R_Success { get; set; }
        public int R_Code { get; set; }
        public string R_Error { get; set; }
        public string R_Message { get; set; }
        public List<DataList> DataLists { get; set; }

    }
}
