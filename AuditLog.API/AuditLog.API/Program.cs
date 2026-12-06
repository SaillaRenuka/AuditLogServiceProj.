using AuditLog.API.Middleware;
using AuditLog.Application.Interfaces;
using AuditLog.Application.Services;
using AuditLog.Infrastructure.Persistence;
using AuditLog.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration["Redis"];
    options.InstanceName = "AuditLog";
}

);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AuditLogDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("AuditLogConnection"));
});
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();
builder.Services.AddCors(options =>
{
options.AddPolicy("AngularApp", policy=>
        {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();

        });

});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AngularApp");

app.UseAuthorization();
app.UseMiddleware<ExceptionHandlingMiddleware>();



app.MapControllers();

app.Run();
