var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5001); 
});

var app = builder.Build();

app.MapControllers();

app.Run();