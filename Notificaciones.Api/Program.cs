using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Notificaciones.Api.Data;
using Notificaciones.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<NotificacionesDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("NotificacionesConnection")));

builder.Services.AddScoped<EmailService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Notificaciones.Api", Version = "v1" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Notificaciones.Api v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseRouting();
app.UseAuthorization();
app.MapControllers();
app.Run();
