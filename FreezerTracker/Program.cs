using FreezerTracker.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<FreezerDb>();

var app = builder.Build();

app.Services.GetRequiredService<FreezerDb>().Initialize();

app.MapGet("/", () => Results.Text("Hello, World", "text/plain"));
app.MapGet("/i/{id}", (string id) => $"Scanned item ID: {id}");

app.Run();
