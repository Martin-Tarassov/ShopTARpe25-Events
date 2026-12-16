using Microsoft.EntityFrameworkCore;
using ShopTARpe25.Core.Domain;
using ShopTARpe25.Core.Dto;
using ShopTARpe25.Core.ServiceInterface;
using ShopTARpe25.Data;


namespace ShopTARpe25.ApplicationServices.Services
{
    public class RegistrationServices : IRegistrationServices
    {
        private readonly ShopTARpe25Context _context;

        public RegistrationServices
            (
                ShopTARpe25Context context
            )
        {
            _context = context;
        }

        public async Task<Registration> Register(RegistrationDto dto)
        {
            var schoolEvent = await _context.SchoolEvents
                .FirstOrDefaultAsync(x => x.Id == dto.SchoolEventId);

            var exists = await _context.Registrations
                .AnyAsync(x => x.SchoolEventId == dto.SchoolEventId && x.Email == dto.Email);

            if (schoolEvent == null || exists)
            {
                return null;
            }

            var confirmed = await _context.Registrations
                .CountAsync(x => x.SchoolEventId == dto.SchoolEventId && !x.IsWaiting);

            Registration domain = new Registration()
            {
                Id = Guid.NewGuid(),
                SchoolEventId = dto.SchoolEventId,
                StudentName = dto.StudentName,
                Email = dto.Email,
                IsWaiting = confirmed >= schoolEvent.MaxParticipants,
                RegisteredAt = DateTime.Now,
            };

            await _context.Registrations.AddAsync(domain);
            await _context.SaveChangesAsync();

            return domain;
        }

        public async Task<Registration> Cancel(RegistrationDto dto)
        {
            var registration = await _context.Registrations
                .FirstOrDefaultAsync(x => x.Id == dto.Id);

            _context.Registrations.Remove(registration);

            if (!registration.IsWaiting)
            {
                var next = await _context.Registrations
                    .Where(x => x.SchoolEventId == registration.SchoolEventId && x.IsWaiting)
                    .OrderBy(x => x.RegisteredAt)
                    .FirstOrDefaultAsync();

                if (next != null)
                {
                    next.IsWaiting = false;
                }
            }

            await _context.SaveChangesAsync();

            return registration;
        }

        public async Task<Registration> RemoveRegistrations(RegistrationDto[] dtos)
        {
            foreach (var dto in dtos)
            {
                var registration = await _context.Registrations
                    .FirstOrDefaultAsync(x => x.Id == dto.Id);

                _context.Registrations.Remove(registration);
                await _context.SaveChangesAsync();
            }

            return null;
        }
    }
}