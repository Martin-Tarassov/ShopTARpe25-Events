using Microsoft.EntityFrameworkCore;
using ShopTARpe25.Core.Domain;
using ShopTARpe25.Core.Dto;
using ShopTARpe25.Core.ServiceInterface;
using ShopTARpe25.Data;


namespace ShopTARpe25.ApplicationServices.Services
{
    public class SchoolEventServices : ISchoolEventServices
    {
        private readonly ShopTARpe25Context _context;
        private readonly IRegistrationServices _registrationServices;

        public SchoolEventServices
            (
                ShopTARpe25Context context,
                IRegistrationServices registrationServices
            )
        {
            _context = context;
            _registrationServices = registrationServices;
        }


        public async Task<SchoolEvent> Create(SchoolEventDto dto)
        {
            SchoolEvent domain = new SchoolEvent();

            domain.Id = Guid.NewGuid();
            domain.Title = dto.Title;
            domain.Location = dto.Location;
            domain.StartsAt = dto.StartsAt;
            domain.MaxParticipants = dto.MaxParticipants;
            domain.CreatedAt = DateTime.Now;
            domain.ModifiedAt = DateTime.Now;

            await _context.SchoolEvents.AddAsync(domain);
            await _context.SaveChangesAsync();

            return domain;
        }

        public async Task<SchoolEvent> Update(SchoolEventDto dto)
        {
            SchoolEvent domain = new SchoolEvent();

            domain.Id = (Guid)dto.Id;
            domain.Title = dto.Title;
            domain.Location = dto.Location;
            domain.StartsAt = dto.StartsAt;
            domain.MaxParticipants = dto.MaxParticipants;
            domain.CreatedAt = (DateTime)dto.CreatedAt;
            domain.ModifiedAt = DateTime.Now;

            _context.SchoolEvents.Update(domain);
            await _context.SaveChangesAsync();

            return domain;
        }
        public async Task<SchoolEvent> DetailAsync(Guid id)
        {
            var result = await _context.SchoolEvents
                .FirstOrDefaultAsync(x => x.Id == id);

            return result;
        }

        public async Task<SchoolEvent> Delete(Guid id)
        {
            var result = await _context.SchoolEvents
                .FirstOrDefaultAsync(x => x.Id == id);

            var registrations = await _context.Registrations
                .Where(x => x.SchoolEventId == id)
                .Select(y => new RegistrationDto
                {
                    Id = y.Id,
                    SchoolEventId = y.SchoolEventId,
                }).ToArrayAsync();

            await _registrationServices.RemoveRegistrations(registrations);
            _context.SchoolEvents.Remove(result);
            await _context.SaveChangesAsync();

            return result;
        }
    }
}