using Identity.Infrastructure;
using ServiceCollectionExtensions = Identity.Infrastructure.ServiceCollectionExtensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
ServiceCollectionExtensions.SetConfiguration(builder.Configuration);
builder.Services.AddServiceOptions();
builder.Services.AddServices();
builder.Services.AddHttpClientServices();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
