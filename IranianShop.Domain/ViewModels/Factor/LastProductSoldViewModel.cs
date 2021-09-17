using System.Collections.Generic;

namespace IranianShop.Domain.ViewModels.Factor
{
    public class LastProductSoldViewModel
    {
        public string UserName { get; set; }
        public List<string> ProductsImages { get; set; }
        public double TotalPrice { get; set; }
        public string UserImage { get; set; }
    }
}
