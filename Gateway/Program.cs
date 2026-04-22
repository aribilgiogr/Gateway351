using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("ocelot.json");

builder.Services.AddOcelot();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseStaticFiles();

app.UseSwaggerUI(cfg =>
{
    cfg.SwaggerEndpoint("/ocelot_swagger.json", "Ocelot API Gateway");
});

await app.UseOcelot();

app.Run();
