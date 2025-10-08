using GameStore.Endpoints;
using GameStore.Data;

var builder = WebApplication.CreateBuilder(args);

var ConnString = builder.Configuration.GetConnectionString("GameStore") ?? "Data Source=GameStore.db";
builder.Services.AddSqlite<GameStoreContext>(ConnString);
var app = builder.Build();

app.MapGameEndPoints();

app.MigrateDb();

app.Run();
