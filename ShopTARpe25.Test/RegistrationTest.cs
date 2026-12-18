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
        public async Task Should_Register_WhenExists()
        {
            SchoolEventDto createdto = new()
            {
                Title = "party",
                Location = "Tallinn",
                MaxParticipants = 10,
                StartsAt = DateTime.UtcNow.AddDays(1)
            };
            var schoolevent = await Svc<ISchoolEventServices>().Create(createdto);
            RegistrationDto registerdto = new()
            {
                SchoolEventId = schoolevent.Id,
                StudentName = "Mati",
                Email = "mati@mati.com",          

            };
            var result = await Svc<IRegistrationServices>().Register(registerdto);

            Assert.NotNull(result);
            Assert.Equal(result.Id, schoolevent.Id);

        }
        [Fact]
        public async Task ShouldNot_Register_ByMaxParticipants()
        {
            SchoolEventDto eventDto = new()
            {
                Title = "party",
                Location = "Tallinn",
                MaxParticipants = 1,
                StartsAt = DateTime.UtcNow.AddDays(1)
            };
            var schoolevent = await Svc<ISchoolEventServices>().Create(eventDto);
            RegistrationDto registerdto1 = new()
            {
                SchoolEventId = schoolevent.Id,
                StudentName = "Mati",
                Email = "mati@mati.com",          

            };
            RegistrationDto registerdto2 = new()
            {
                SchoolEventId = schoolevent.Id,
                StudentName = "Kati",
                Email = "kati@kati.com",          

            };
            var result = await Svc<IRegistrationServices>().Register(registerdto1);
            var result2 = await Svc<IRegistrationServices>().Register(registerdto2);

            Assert.NotNull(result);
            Assert.NotNull(result2);
            Assert.False(result.IsWaiting);
            Assert.True(result2.IsWaiting);

        }
        [Fact]
        public async Task Registration_ShouldNotAllowDuplicate()
        {
            SchoolEventDto eventDto = new()
            {
                Title = "party",
                Location = "Tallinn",
                MaxParticipants = 10,
                StartsAt = DateTime.UtcNow.AddDays(1)
            };
            var schoolevent = await Svc<ISchoolEventServices>().Create(eventDto);
            RegistrationDto registerdto = new()
            {
                SchoolEventId = schoolevent.Id,
                StudentName = "Mati",
                Email = "mati@mati.com",

            };
            var result = await Svc<IRegistrationServices>().Register(registerdto);
            var duplicate = await Svc<IRegistrationServices>().Register(registerdto);

            Assert.NotNull(result);
            Assert.Null(duplicate);
        }

        [Fact]
        public async Task Should_Register_WaitingList()
        {
            SchoolEventDto eventDto = new()
            {
                Title = "party",
                Location = "Tallinn",
                MaxParticipants = 1,
                StartsAt = DateTime.UtcNow.AddDays(1)
            };
            var schoolevent = await Svc<ISchoolEventServices>().Create(eventDto);
            RegistrationDto registerdto1 = new()
            {
                SchoolEventId = schoolevent.Id,
                StudentName = "Mati",
                Email = "mati@mati.com",

            };
            RegistrationDto registerdto2 = new()
            {
                SchoolEventId = schoolevent.Id,
                StudentName = "Kati",
                Email = "kati@kati.com",

            };
            var result = await Svc<IRegistrationServices>().Register(registerdto1);
            var result2 = await Svc<IRegistrationServices>().Register(registerdto2);

           var updated = await Svc<ISchoolEventServices>().Update(eventDto);


            Assert.NotNull(result);
            Assert.NotNull(result2);
            Assert.False(result.IsWaiting);
            Assert.True(result2.IsWaiting);
        }
        
    }
}
