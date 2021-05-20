using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IranianShop.Domain.SmsModels
{
   public class OTPResponse
    {
        public bool R_Success { get; set; }
        public int R_Code { get; set; }
        public string R_Message { get; set; }
    }
}
