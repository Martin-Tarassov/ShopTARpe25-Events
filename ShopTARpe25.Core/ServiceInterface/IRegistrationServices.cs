using ShopTARpe25.Core.Domain;
using ShopTARpe25.Core.Dto;


namespace ShopTARpe25.Core.ServiceInterface
{
    public interface IRegistrationServices
    {
        Task<Registration> Register(RegistrationDto dto);
        Task<Registration> Cancel(RegistrationDto dto);
        Task<Registration> RemoveRegistrations(RegistrationDto[] dtos);
    }
}