using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using SafeShift.Api.Data;
using SafeShift.Api.Domain;

namespace SafeShift.Api.Incidents;

[ApiController]
[Route("api/incidents")]                          // blank 1: the URL, e.g. /api/incidents
[Authorize(Roles = "Worker")]                  // blank 2: only this role can report
public class IncidentsController(SafeShiftDbContext db) : ControllerBase   // blank 3: same as AuthController
{
    // POST /api/incidents
    [HttpPost]                               // blank 4: Get or Post?
    public async Task<IActionResult> Create(CreateIncidentRequest request)
    {
        //the reporting
        var userId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        var user = await db.Users.Include(u => u.Site).FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null || user.SiteId is null)
            return BadRequest(new { message = "You are not assigned to a site." });
        
        
        //B2 is the report already sent? then the phone retry brings the same ClientId, so we must not create a second incident. We return the existing incident's Id and ReferenceNo, and a flag alreadySaved=true.
        //var existing = make box exisitng hold what we find. what find is 
        //await is = wait for db to answer. table is Incidents from db.incidents
        //FirstOrDefaultAsync=method  find the 1st rec matches the condition its from  EF core.
        var existing = await db.Incidents.FirstOrDefaultAsync(i=> i.ClientId == request.ClientId);
        if(existing is not null){
            return Ok(new { existing.Id, existing.ReferenceNo, alreadySaved=true});
        }

        var incident = new Incident
        {
            ClientId = request.ClientId,
            Type = request.Type,
            Title = request.Title,
            Description = request.Description,
            Severity = request.Severity,
            AnyoneHurt = request.AnyoneHurt,
            AreaMadeSafe = request.AreaMadeSafe,
            IsAnonymous = request.IsAnonymous,
            ReportedAt = request.ReportedAt,
            SyncedAt = DateTimeOffset.UtcNow,
            ReportedById = user.Id,
            UpdatedAt = DateTimeOffset.UtcNow,

            SiteId = user.SiteId.Value
        };
        var count = await  db.Incidents.CountAsync();
        incident.ReferenceNo = $"SS-{DateTime.UtcNow:yyyy}-{count+1:D4}";

        db.Incidents.Add(incident);
        await db.SaveChangesAsync();

        return Ok(new { incident.Id, incident.ReferenceNo, alreadySaved=false});
           }

   //getapi/incidents/mine: list the reports this worker sent, newest first
    [HttpGet("mine")]                               // blank 4: Get or Post?
    public async Task<IActionResult> Mine()  // no borang needed, why? because we are not sending any data in the body of the request, we are just retrieving data based on the authenticated user.
    {
        // 5a. who is calling? (copy from Create)
        var userId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        // 5b. find this worker's incidents
        var incidents = await db.Incidents
            .Where(i => i.ReportedById == userId)     // filter: ReportedById equals userId
            .OrderByDescending(i => i.ReportedAt)
            .Select(i=> new IncidentSummary(i.Id, i.ReferenceNo, i.Type,i.Title, i.Severity,i.Status, i.ReportedAt))    // order: newest ReportedAt first
            .ToListAsync();                           // get many rows

        // 5c. (nothing to save, we're only reading)

        // 5d. reply with the list → Ok(...)
        return Ok(incidents);
    }
}

    