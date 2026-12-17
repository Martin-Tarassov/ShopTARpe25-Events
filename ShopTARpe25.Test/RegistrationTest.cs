using ShopTARpe25.Core.Dto;
using ShopTARpe25.Core.ServiceInterface;
using ShopTARpe25.Core.Domain;
using ShopTARpe25.Data;
using ShopTARpe25.Data.Migrations;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Internal;

namespace ShopTARpe25.Test
{
    public class RegistrationTest : TestBase
    {
        [Fact]
        public async Task Shoukd()
        {
            SchoolEventDto createdto = new()
            {
                Title = "party",
                Location = "Tallinn",
                MaxParticipants = 10,
                StartsAt = DateTime.UtcNow.AddDays(1)
            };
            await Svc<ISchoolEventServices>().Create(createdto);
            RegistrationDto registerdto = new()
            {
                SchoolEventId = Guid.NewGuid(),
                StudentName = "Mati",
                Email = "mati@mati.com",
                IsWaiting = true,
                RegisteredAt = DateTime.UtcNow

            };
            var result = await Svc<IRegistrationServices>().Register(registerdto);

            Assert.NotNull(result);
        }
    }
}
