using Calc;

var app = WebApplication.CreateBuilder(args).Build();

app.MapGet("/", () => "Hello from CI/CD!");
app.MapGet("/add/{a:int}/{b:int}", (int a, int b) => new Calculator().Add(a, b));

app.Run();