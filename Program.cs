// Program.cs
// Entry point. Registers the services the API needs and maps the controllers.

using NflTeamsApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Adds support for controller classes such as TeamsController.
builder.Services.AddControllers();

// TeamStore holds the in-memory list of teams. It is registered as a
// singleton so every request shares the SAME list; otherwise each request
// would get a fresh copy and created/deleted teams would disappear.
builder.Services.AddSingleton<TeamStore>();

var app = builder.Build();

// Routes incoming requests (like GET /api/teams) to controller actions.
app.MapControllers();

app.Run();
