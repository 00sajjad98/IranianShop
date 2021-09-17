using AutoMapper;
using IranianShop.Domain.Entities;
using IranianShop.Domain.ViewModels.AuthViewModels;
using IranianShop.Domain.ViewModels.ContactUs;
using IranianShop.Domain.ViewModels.User;

namespace IranianShop.Service.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<RegisterViewModel, User>();
            CreateMap<ContactUsViewModel, ContactUs>();
            CreateMap<CreateUserOnAdminViewModel, User>();
            CreateMap<User, CreateUserOnAdminViewModel>();
            CreateMap<User, UserLoggedInViewModel>();
            CreateMap<User, EditUserOnAdminViewModel>();
            CreateMap<EditUserOnAdminViewModel, User>();
            CreateMap<DeleteUserOnAdminViewModel, User>();
            CreateMap<User, DeleteUserOnAdminViewModel>();

        }
    }
}
