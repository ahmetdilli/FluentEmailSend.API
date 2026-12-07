using FluentEmailSend.API.Interfaces;
using FluentEmailSend.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IMailService, MailService>();
builder.Services.AddSingleton<ILogger>(sp =>
{
    var loggerFactory = sp.GetRequiredService<ILoggerFactory>();
    return loggerFactory.CreateLogger("MailService");
});

// SMTP Configuration
var smtpSettings = builder.Configuration
    .GetSection("Smtp");

var smtpHost = smtpSettings["Host"] ?? "localhost";

var smtpPort = smtpSettings.GetValue<int>("Port");

var fromEmail = smtpSettings["From"]
    ?? "ahmetdilli@demo.com";

var displayName = smtpSettings["DisplayName"]
    ?? "FluentEmail Example Dilli";

// FluentEmail Configuration
builder.Services.AddFluentEmail(fromEmail, displayName)
    .AddSmtpSender(smtpHost, smtpPort);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(app =>
    {
        app.SwaggerEndpoint("/swagger/v1/swagger.json", "FluentEmailSend.API v1");
        app.RoutePrefix = "swagger"; // Set Swagger UI at the root path
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
