using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IranianShop.Domain.ViewModels.Factor
{
    public class LastProductSoldViewModel
    {
        public string UserName { get; set; }
        public List<string> ProductsImages { get; set; }
        public double TotalPrice { get; set; }
    }
}
