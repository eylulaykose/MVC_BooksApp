using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);



builder.Configuration.AddJsonFile("ocelot.json");

builder.Services.AddOcelot();

// Add services to the container.
var app = builder.Build();

await app.UseOcelot();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();



app.Run();

