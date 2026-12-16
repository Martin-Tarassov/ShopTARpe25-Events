using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopTARpe25.Core.Dto;
using ShopTARpe25.Core.ServiceInterface;
using ShopTARpe25.Data;
using ShopTARpe25.Models.Events;


namespace ShopTARpe25.Controllers
{
    public class EventsController : Controller
    {
        private readonly ShopTARpe25Context _context;
        private readonly ISchoolEventServices _schoolEventServices;
        private readonly IRegistrationServices _registrationServices;

        public EventsController
            (
                ShopTARpe25Context context,
                ISchoolEventServices schoolEventServices,
                IRegistrationServices registrationServices
            )
        {
            _context = context;
            _schoolEventServices = schoolEventServices;
            _registrationServices = registrationServices;
        }

        public IActionResult Index()
        {
            var result = _context.SchoolEvents
                .OrderBy(x => x.StartsAt)
                .Select(x => new EventIndexViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    Location = x.Location,
                    StartsAt = x.StartsAt,
                    MaxParticipants = x.MaxParticipants,
                });

            return View(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            EventCreateUpdateViewModel result = new();

            result.StartsAt = DateTime.Now.AddDays(1);
            result.MaxParticipants = 10;

            return View("CreateUpdate", result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(EventCreateUpdateViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Title))
            {
                ModelState.AddModelError("Title", "Title is required.");
            }

            if (model.MaxParticipants < 1)
            {
                ModelState.AddModelError("MaxParticipants", "Limit must be at least 1.");
            }

            if (model.StartsAt <= DateTime.Now)
            {
                ModelState.AddModelError("StartsAt", "Date must be in the future.");
            }

            if (!ModelState.IsValid)
            {
                return View("CreateUpdate", model);
            }

            var dto = new SchoolEventDto()
            {
                Title = model.Title,
                Location = model.Location,
                StartsAt = model.StartsAt,
                MaxParticipants = model.MaxParticipants,
            };

            var result = await _schoolEventServices.Create(dto);

            if (result == null)
            {
                ModelState.AddModelError("", "Event creation failed.");
                return View(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(Guid id)
        {
            var result = await _schoolEventServices.DetailAsync(id);

            if (result == null)
            {
                return NotFound();
            }

            var vm = new EventCreateUpdateViewModel();

            vm.Id = result.Id;
            vm.Title = result.Title;
            vm.Location = result.Location;
            vm.StartsAt = result.StartsAt;
            vm.MaxParticipants = result.MaxParticipants;
            vm.CreatedAt = result.CreatedAt;
            vm.ModifiedAt = result.ModifiedAt;

            return View("CreateUpdate", vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(EventCreateUpdateViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.Title))
            {
                ModelState.AddModelError("Title", "Title is required.");
            }

            if (vm.MaxParticipants < 1)
            {
                ModelState.AddModelError("MaxParticipants", "Limit must be at least 1.");
            }

            if (vm.StartsAt <= DateTime.Now)
            {
                ModelState.AddModelError("StartsAt", "Date must be in the future.");
            }

            if (!ModelState.IsValid)
            {
                return View("CreateUpdate", vm);
            }

            var dto = new SchoolEventDto
            {
                Id = vm.Id,
                Title = vm.Title,
                Location = vm.Location,
                StartsAt = vm.StartsAt,
                MaxParticipants = vm.MaxParticipants,
                CreatedAt = vm.CreatedAt,
                ModifiedAt = vm.ModifiedAt,
            };

            var result = await _schoolEventServices.Update(dto);

            if (result == null)
            {
                ModelState.AddModelError("", "Event update failed.");
                return View(nameof(Index));
            }

            var schoolEvent = result.Id;

            return RedirectToAction(nameof(Update), new { id = schoolEvent });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _schoolEventServices.DetailAsync(id);

            if (result == null)
            {
                return NotFound();
            }

            RegistrationViewModel[] registrations = await RegistrationsFromDatabase(id);

            var vm = new EventDeleteViewModel();

            vm.Id = result.Id;
            vm.Title = result.Title;
            vm.Location = result.Location;
            vm.StartsAt = result.StartsAt;
            vm.MaxParticipants = result.MaxParticipants;
            vm.CreatedAt = result.CreatedAt;
            vm.ModifiedAt = result.ModifiedAt;
            vm.Registrations.AddRange(registrations);

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmation(Guid id)
        {
            var schoolEvent = await _schoolEventServices.DetailAsync(id);

            if (schoolEvent == null)
            {
                return RedirectToAction(nameof(Index));
            }

            await _schoolEventServices.Delete(id);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            var result = await _schoolEventServices.DetailAsync(id);

            if (result == null)
            {
                ModelState.AddModelError("", "Event detail failed.");
                return View(nameof(Index));
            }

            RegistrationViewModel[] registrations = await RegistrationsFromDatabase(id);

            var vm = new EventDetailsViewModel();

            vm.Id = result.Id;
            vm.Title = result.Title;
            vm.Location = result.Location;
            vm.StartsAt = result.StartsAt;
            vm.MaxParticipants = result.MaxParticipants;
            vm.CreatedAt = result.CreatedAt;
            vm.ModifiedAt = result.ModifiedAt;
            vm.Registrations.AddRange(registrations);

            return View(vm);
        }

        private async Task<RegistrationViewModel[]> RegistrationsFromDatabase(Guid id)
        {
            var result = await _context.Registrations
                .Where(x => x.SchoolEventId == id)
                .OrderBy(x => x.RegisteredAt)
                .Select(y => new RegistrationViewModel
                {
                    Id = y.Id,
                    SchoolEventId = y.SchoolEventId,
                    StudentName = y.StudentName,
                    Email = y.Email,
                    IsWaiting = y.IsWaiting,
                    RegisteredAt = y.RegisteredAt,
                }).ToArrayAsync();

            return result;
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegistrationViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.StudentName) || string.IsNullOrWhiteSpace(vm.Email)
                || !vm.Email.Contains('@'))
            {
                TempData["Message"] = "Please enter a valid name and email.";
                return RedirectToAction(nameof(Details), new { id = vm.SchoolEventId });
            }

            var schoolEvent = await _schoolEventServices.DetailAsync(vm.SchoolEventId);

            if (schoolEvent == null)
            {
                return NotFound();
            }

            if (schoolEvent.StartsAt <= DateTime.Now)
            {
                TempData["Message"] = "Event has already started.";
                return RedirectToAction(nameof(Details), new { id = vm.SchoolEventId });
            }

            var dto = new RegistrationDto()
            {
                SchoolEventId = vm.SchoolEventId,
                StudentName = vm.StudentName.Trim(),
                Email = vm.Email.Trim().ToLower(),
            };

            var result = await _registrationServices.Register(dto);

            if (result == null)
            {
                TempData["Message"] = "This email is already registered.";
            }
            else if (result.IsWaiting)
            {
                TempData["Message"] = "Event is full. You were added to the waiting list.";
            }
            else
            {
                TempData["Message"] = "Registration successful.";
            }

            return RedirectToAction(nameof(Details), new { id = vm.SchoolEventId });
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(RegistrationViewModel vm)
        {
            var dto = new RegistrationDto()
            {
                Id = vm.Id
            };

            var registration = await _registrationServices.Cancel(dto);

            if (registration == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var schoolEventId = registration.SchoolEventId;

            return RedirectToAction(nameof(Details), new { id = schoolEventId });
        }
    }
}