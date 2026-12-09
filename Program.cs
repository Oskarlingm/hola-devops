var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => HomePage.Get());

app.Run();
