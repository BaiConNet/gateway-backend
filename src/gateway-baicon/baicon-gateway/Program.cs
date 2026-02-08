using baicon_dependencyInjection;
using Microsoft.OpenApi.Models;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
builder.Services.AddOcelot(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddSecurityDependencies();

builder.Services.AddControllers();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Gateway Baicon",
        Version = "v0",
        Description = "Api that authenticate and redirects requests",
        Contact = new OpenApiContact()
        {
            Name = "Igor Lima",
            Url = new Uri("https://github.com/BaiConNet/gateway-backend"),
        }
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.UseRouting();

app.UseWhen(context => context.Request.Path.StartsWithSegments("/auth/token"), appBuilder =>
{
    appBuilder.UseMiddleware<baicon_gateway.Middleware.AuthRequestHandler>();
});

//await app.UseOcelot();

app.MapControllers();

app.Run();
