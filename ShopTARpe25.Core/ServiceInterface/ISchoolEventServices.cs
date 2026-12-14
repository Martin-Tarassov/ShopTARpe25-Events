using ShopTARpe25.Core.Domain;
using ShopTARpe25.Core.Dto;

namespace ShopTARpe25.Core.ServiceInterface
{
    public interface ISchoolEventServices
    {
        Task<SchoolEvent> Create(SchoolEventDto dto);
        Task<SchoolEvent?> Update(SchoolEventDto dto);
        Task<SchoolEvent?> DetailAsync(Guid id);
        Task<SchoolEvent?> Delete(Guid id);
        Task<Registration> Register(Guid eventId, string name, string email);
        Task<Registration?> Cancel(Guid registrationId);
    }
}