# NFL Teams API

A RESTful management API built with ASP.NET Core Web API. It stores NFL teams in memory and supports creating, reading, updating, deleting, and searching them.

## Requirements

- [.NET SDK](https://dotnet.microsoft.com/download) 8.0 or newer. Check with `dotnet --version`.
- If your SDK is newer than 8, open `NflTeamsApi.csproj` and change `net8.0` to match it (for example `net10.0`).
- A tool to send requests: the included `NflTeamsApi.http` file (Visual Studio 2022 17.8+, or VS Code with the REST Client extension), Postman, or `curl`.

## How to run

```bash
cd NflTeamsApi
dotnet run
```

The API listens on **http://localhost:5080**. If the terminal shows a different address, use that one instead (and update `@baseUrl` in `NflTeamsApi.http`). Stop the app with Ctrl+C.

Data is stored in memory, so it resets to the seven sample teams every time the app restarts.

## The model

Each team has seven properties:

| Property | Type | Validation rule |
|---|---|---|
| `id` | int | Assigned by the server |
| `name` | string | Required, 2 to 50 characters |
| `city` | string | Required, 2 to 50 characters |
| `conference` | string | Required, must be `AFC` or `NFC` |
| `division` | string | Required, must be `North`, `South`, `East`, or `West` |
| `superBowlWins` | int | 0 to 15 |
| `foundedYear` | int | 1900 to 2100 |

Sample data: Chiefs, Eagles, Cowboys, Patriots, Packers, 49ers, and Bills (ids 1 to 7). Win counts and founding years are approximate; adjust them if you like.

## Routes

| Method | Route | Description | Success | Errors |
|---|---|---|---|---|
| GET | `/api/teams` | Get all teams | 200 OK | |
| GET | `/api/teams/{id}` | Get one team | 200 OK | 404 if the id does not exist |
| POST | `/api/teams` | Create a team | 201 Created | 400 if the body is invalid |
| PUT | `/api/teams/{id}` | Replace a team | 200 OK | 400 if invalid or the body id differs from the URL id; 404 if missing |
| DELETE | `/api/teams/{id}` | Delete a team | 204 No Content | 404 if missing |
| GET | `/api/teams/search?conference=NFC&city=phil` | Filter with LINQ | 200 OK (empty list if nothing matches) | 400 if no parameter is given or the conference is not AFC/NFC |

### Search endpoint

`/api/teams/search` filters by `conference` (exact match, not case-sensitive) and/or `city` (partial match, not case-sensitive). It uses LINQ `Where` to narrow the list. Examples:

- `/api/teams/search?conference=AFC` returns Chiefs, Patriots, and Bills.
- `/api/teams/search?city=phil` returns the Eagles.

## Example requests and responses

**POST /api/teams**

```json
{
  "name": "Ravens",
  "city": "Baltimore",
  "conference": "AFC",
  "division": "North",
  "superBowlWins": 2,
  "foundedYear": 1996
}
```

Response: `201 Created`, with a `Location` header and the new team including its `id` (8 on a fresh start).

**Invalid request** (empty name, conference `XFL`, 99 wins) returns `400 Bad Request` with an error for each broken rule:

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Name": ["Name is required."],
    "Conference": ["Conference must be AFC or NFC."],
    "SuperBowlWins": ["SuperBowlWins must be between 0 and 15."]
  }
}
```

**Missing record** (`GET /api/teams/999`) returns `404 Not Found`:

```json
{ "message": "Team with id 999 was not found." }
```

## Test steps

Open `NflTeamsApi.http`, start the app, and send the requests in order on a fresh start (the ids below assume the new team gets id 8).

| # | Request | Expected |
|---|---|---|
| 1 | GET `/api/teams` | 200, seven teams |
| 2 | GET `/api/teams/1` | 200, the Chiefs |
| 3 | POST `/api/teams` (Ravens) | 201, new team with id 8 |
| 4 | PUT `/api/teams/8` (change `superBowlWins` to 3) | 200, updated team |
| 5 | DELETE `/api/teams/8` | 204, no body |
| 6 | GET `/api/teams/999` | 404 |
| 7 | GET `/api/teams/search?conference=NFC` | 200, NFC teams only |
| 8 | POST with invalid data (request 9 in the file) | 400 with error list |

Equivalent `curl` commands:

```bash
curl http://localhost:5080/api/teams
curl http://localhost:5080/api/teams/1
curl -X POST http://localhost:5080/api/teams -H "Content-Type: application/json" \
  -d '{"name":"Ravens","city":"Baltimore","conference":"AFC","division":"North","superBowlWins":2,"foundedYear":1996}'
curl -X PUT http://localhost:5080/api/teams/8 -H "Content-Type: application/json" \
  -d '{"name":"Ravens","city":"Baltimore","conference":"AFC","division":"North","superBowlWins":3,"foundedYear":1996}'
curl -X DELETE http://localhost:5080/api/teams/8
curl -i http://localhost:5080/api/teams/999
curl "http://localhost:5080/api/teams/search?conference=NFC"
```

## Project structure

```
NflTeamsApi/
├── Controllers/TeamsController.cs   # All routes
├── Data/TeamStore.cs                # In-memory list and sample data
├── Models/Team.cs                   # Model and validation rules
├── Properties/launchSettings.json   # Port 5080
├── Program.cs                       # Startup
├── NflTeamsApi.csproj
└── NflTeamsApi.http                 # Test requests
```

## Design decisions

- **Data annotations for validation.** Rules live on the model, and `[ApiController]` returns 400 automatically, so the controller stays short.
- **Server-assigned ids.** A client-supplied `id` on POST is ignored, which prevents duplicate or conflicting ids.
- **Id check on PUT.** If the body contains an `id` that differs from the URL, the request is rejected with 400 instead of silently picking one.
- **Singleton `TeamStore`.** Every request shares one list; a lock protects it from simultaneous changes.
- **`{id:int}` route constraint.** It keeps `/api/teams/search` from being read as an id.
- **Empty search results return 200.** "Nothing matched" is a valid answer to a search, whereas a missing id is a 404.
- **In-memory storage.** It keeps setup simple. A real database (for example Entity Framework Core with SQLite) would be the next step.
