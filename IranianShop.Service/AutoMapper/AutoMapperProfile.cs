using AutoMapper;
using IranianShop.Domain.Entities;
using IranianShop.Domain.ViewModels.AuthViewModels;

namespace IranianShop.Service.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<RegisterViewModel, User>();
        }
    }
}
