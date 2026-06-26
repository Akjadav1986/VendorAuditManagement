using System.Text.Json.Serialization;
using VendorAudit.Api.Repositories;
using VendorAudit.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy => policy
        .WithOrigins("http://localhost:5173", "https://localhost:5173")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddSingleton<IVendorRepository, InMemoryVendorRepository>();
builder.Services.AddSingleton<IAiAuditAssistant, StubAiAuditAssistant>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("ReactApp");

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
