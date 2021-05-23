using AutoMapper;
using IranianShop.Domain.Entities;
using IranianShop.Domain.ViewModels.AuthViewModels;
using IranianShop.Domain.ViewModels.ContactUs;

namespace IranianShop.Service.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<RegisterViewModel, User>();
            CreateMap<ContactUsViewModel, ContactUs>();
        }
    }
}
