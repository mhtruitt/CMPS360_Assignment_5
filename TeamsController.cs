// Controllers/TeamsController.cs
// Handles every request whose URL starts with /api/teams.
//
// [ApiController] turns on automatic behavior:
//   - the request body is read into the Team parameter,
//   - the validation attributes on Team are checked, and
//   - if they fail, HTTP 400 is returned BEFORE the method body runs.

using Microsoft.AspNetCore.Mvc;
using NflTeamsApi.Data;
using NflTeamsApi.Models;

namespace NflTeamsApi.Controllers;

[ApiController]
[Route("api/[controller]")] // [controller] becomes "teams", giving /api/teams
public class TeamsController : ControllerBase
{
    private readonly TeamStore _store;

    // ASP.NET Core supplies the shared TeamStore (dependency injection).
    public TeamsController(TeamStore store)
    {
        _store = store;
    }

    // GET /api/teams
    // Returns every team. 200 OK.
    [HttpGet]
    public ActionResult<IEnumerable<Team>> GetAll()
    {
        return Ok(_store.GetAll());
    }

    // GET /api/teams/3
    // Returns one team, or 404 Not Found if the Id does not exist.
    // ":int" makes the route match only numbers, so it does not clash
    // with the /search route below.
    [HttpGet("{id:int}")]
    public ActionResult<Team> GetById(int id)
    {
        // LINQ: FirstOrDefault returns the first match, or null if none.
        var team = _store.GetAll().FirstOrDefault(t => t.Id == id);

        if (team is null)
        {
            return NotFound(new { message = $"Team with id {id} was not found." });
        }

        return Ok(team);
    }

    // GET /api/teams/search?conference=NFC
    // GET /api/teams/search?city=phil
    // GET /api/teams/search?conference=NFC&city=dallas
    // Advanced endpoint: filters by conference and/or city using LINQ.
    [HttpGet("search")]
    public ActionResult<IEnumerable<Team>> Search([FromQuery] string? conference, [FromQuery] string? city)
    {
        bool hasConference = !string.IsNullOrWhiteSpace(conference);
        bool hasCity = !string.IsNullOrWhiteSpace(city);

        // Require at least one filter.
        if (!hasConference && !hasCity)
        {
            return BadRequest(new { message = "Provide at least one search parameter: conference or city." });
        }

        // Reject a conference value that is not AFC or NFC.
        var validConferences = new[] { "AFC", "NFC" };
        if (hasConference &&
            !validConferences.Any(c => c.Equals(conference!.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            return BadRequest(new { message = "Conference must be AFC or NFC." });
        }

        // LINQ: start with every team, then narrow the results with Where.
        IEnumerable<Team> results = _store.GetAll();

        if (hasConference)
        {
            results = results.Where(t =>
                t.Conference.Equals(conference!.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (hasCity)
        {
            // Contains makes this a partial match: "phil" finds Philadelphia.
            results = results.Where(t =>
                t.City.Contains(city!.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        // An empty list (200 OK) simply means nothing matched.
        return Ok(results.OrderBy(t => t.Name).ToList());
    }

    // POST /api/teams
    // Creates a team. 201 Created plus a Location header pointing at the
    // new team. Invalid bodies get an automatic 400.
    [HttpPost]
    public ActionResult<Team> Create(Team team)
    {
        var created = _store.Add(team);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT /api/teams/8
    // Replaces an existing team. 200 OK with the updated team, 400 for a
    // bad body, or 404 if the Id does not exist.
    [HttpPut("{id:int}")]
    public ActionResult<Team> Update(int id, Team team)
    {
        // If the body includes an Id, it must match the Id in the URL.
        if (team.Id != 0 && team.Id != id)
        {
            return BadRequest(new { message = "The Id in the request body must match the Id in the URL." });
        }

        var updated = _store.Update(id, team);

        if (updated is null)
        {
            return NotFound(new { message = $"Team with id {id} was not found." });
        }

        return Ok(updated);
    }

    // DELETE /api/teams/8
    // Removes a team. 204 No Content on success, 404 if it does not exist.
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!_store.Remove(id))
        {
            return NotFound(new { message = $"Team with id {id} was not found." });
        }

        return NoContent();
    }
}
