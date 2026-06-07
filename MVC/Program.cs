var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient("WebAPI", client =>
{
    client.BaseAddress = new Uri("https://localhost:7217/"); // Web API base URL
});
var app = builder.Build();


app.MapControllers();
app.Run();
