// Data/TeamStore.cs
// An in-memory "database": a list of teams plus methods to change it.
// Data resets every time the app restarts. A lock keeps the list safe if
// two requests arrive at the same moment.

using NflTeamsApi.Models;

namespace NflTeamsApi.Data;

public class TeamStore
{
    private readonly object _lock = new();

    // Sample data: seven teams, each with an Id and six other properties.
    private readonly List<Team> _teams = new()
    {
        new Team { Id = 1, Name = "Chiefs",   City = "Kansas City",   Conference = "AFC", Division = "West",  SuperBowlWins = 4, FoundedYear = 1960 },
        new Team { Id = 2, Name = "Eagles",   City = "Philadelphia",  Conference = "NFC", Division = "East",  SuperBowlWins = 2, FoundedYear = 1933 },
        new Team { Id = 3, Name = "Cowboys",  City = "Dallas",        Conference = "NFC", Division = "East",  SuperBowlWins = 5, FoundedYear = 1960 },
        new Team { Id = 4, Name = "Patriots", City = "Foxborough",    Conference = "AFC", Division = "East",  SuperBowlWins = 6, FoundedYear = 1959 },
        new Team { Id = 5, Name = "Packers",  City = "Green Bay",     Conference = "NFC", Division = "North", SuperBowlWins = 4, FoundedYear = 1919 },
        new Team { Id = 6, Name = "49ers",    City = "San Francisco", Conference = "NFC", Division = "West",  SuperBowlWins = 5, FoundedYear = 1946 },
        new Team { Id = 7, Name = "Bills",    City = "Buffalo",       Conference = "AFC", Division = "East",  SuperBowlWins = 0, FoundedYear = 1960 }
    };

    // The next Id to hand out (the samples use 1 through 7).
    private int _nextId = 8;

    // Returns a copy of the list so callers can run LINQ on it safely.
    public List<Team> GetAll()
    {
        lock (_lock)
        {
            return _teams.ToList();
        }
    }

    // Adds a new team and assigns it a fresh Id.
    public Team Add(Team team)
    {
        lock (_lock)
        {
            team.Id = _nextId++;
            _teams.Add(team);
            return team;
        }
    }

    // Replaces the fields of an existing team. Returns null if the Id
    // does not exist.
    public Team? Update(int id, Team updated)
    {
        lock (_lock)
        {
            var existing = _teams.FirstOrDefault(t => t.Id == id);
            if (existing is null)
            {
                return null;
            }

            existing.Name = updated.Name;
            existing.City = updated.City;
            existing.Conference = updated.Conference;
            existing.Division = updated.Division;
            existing.SuperBowlWins = updated.SuperBowlWins;
            existing.FoundedYear = updated.FoundedYear;
            return existing;
        }
    }

    // Removes a team. Returns false if the Id does not exist.
    public bool Remove(int id)
    {
        lock (_lock)
        {
            return _teams.RemoveAll(t => t.Id == id) > 0;
        }
    }
}
