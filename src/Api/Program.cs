using Calc;

var app = WebApplication.CreateBuilder(args).Build();

app.MapGet("/", () => "Version 2 is live! Hello");
app.MapGet("/add/{a:int}/{b:int}", (int a, int b) => new Calculator().Add(a, b));

app.MapGet("/version", () => Environment.GetEnvironmentVariable("APP_VERSION") ?? "dev");

app.Run();