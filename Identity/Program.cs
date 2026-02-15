using AthenaUnionLibrary.ApiResponse;
using Identity.Infrastructure;
using ServiceCollectionExtensions = Identity.Infrastructure.ServiceCollectionExtensions;

var builder = WebApplication.CreateBuilder(args);

ServiceCollectionExtensions.SetConfiguration(builder.Configuration);

builder.Services.AddServiceOptions();
builder.Services.AddServices();
builder.Services.AddMediatorHandlers();
builder.Services.AddHttpClientServices();

builder.Services.AddControllers();

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<GlobalResponseMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

AppDbSeeder.ApplySeeds(app.Services);

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
