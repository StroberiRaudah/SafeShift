using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using SafeShift.Api.Data;
using SafeShift.Api.Domain;
using SafeShift.Api.Incidents;

namespace SafeShift.Api.Tests;

public class IncidentsControllerTests
{
    // ---------- SETUP
    // // A fake database that lives only in memory, new and empty for each test.
    private static SafeShiftDbContext NewDb()
    {
        var options = new DbContextOptionsBuilder<SafeShiftDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new SafeShiftDbContext(options);

        db.Sites.Add(new Site { Id = 1, Name = "Platform A", Code = "PLA" });
        db.Users.Add(new AppUser { Id = "worker-1", FullName = "Aiman Hakim", Role = UserRole.Worker, SiteId = 1 });
        db.SaveChanges();
        return db;
    }

    // The controller, with a fake "staff pass" (JWT claims) for worker-1.
    private static IncidentsController NewController(SafeShiftDbContext db)
    {
        var pass = new ClaimsPrincipal(new ClaimsIdentity([new Claim(JwtRegisteredClaimNames.Sub, "worker-1")]));
        return new IncidentsController(db)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = pass } }
        };
    }

    // A filled-in borang, like the phone sends.
    private static CreateIncidentRequest NewRequest(Guid clientId) => new(
        clientId, IncidentType.Hazard, "Slip near wash bay", null,
        Severity.Medium, false, true, false, DateTimeOffset.UtcNow);


    [Fact]
    public async Task Same_ClientId_sent_twice_saves_only_one_incident()
    {
      var db = NewDb();
      var controller = NewController(db);
      var request = NewRequest(Guid.NewGuid());

      //act as same borang sent twice
      await controller.Create(request);
      await controller.Create(request);

      //make sure only 1 incident save per clientId
      Assert.Equal(1,await db.Incidents.CountAsync());
    
    }
}
