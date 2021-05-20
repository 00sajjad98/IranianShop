using AutoMapper;
using IranianShop.Domain.Entities;
using IranianShop.Domain.ViewModels.AuthViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IranianShop.Service.AutoMapper
{
 public   class AutoMapperProfile:Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<RegisterViewModel, User>();
        }
    }
}
