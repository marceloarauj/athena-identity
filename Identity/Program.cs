using AthenaUnionLibrary.ApiResponse;
using Identity.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using ServiceCollectionExtensions = Identity.Infrastructure.ServiceCollectionExtensions;

var builder = WebApplication.CreateBuilder(args);

ServiceCollectionExtensions.SetConfiguration(builder.Configuration);

builder.Services.AddServiceOptions();
builder.Services.AddJwtAuthentication();
builder.Services.AddServices();
builder.Services.AddHttpClientServices();

builder.Services.AddControllers();

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info = new OpenApiInfo
        {
            Title = "Athena Identity API",
            Version = "v1",
            Description = "API de identidade, autenticação e autorização da plataforma Athena Students Union. " +
                          "O JWT retornado é gerado localmente com claims de permissão enriquecidas — não é o token do KeyCloak.",
        };

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Token JWT obtido via POST /api/authentication.",
        };

        return Task.CompletedTask;
    });

    options.AddOperationTransformer((operation, context, cancellationToken) =>
    {
        var hasAuthorize = context.Description.ActionDescriptor.EndpointMetadata
            .OfType<IAuthorizeData>()
            .Any();

        if (hasAuthorize)
        {
            operation.Security =
            [
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", null)] = [],
                },
            ];
        }

        return Task.CompletedTask;
    });
});

var app = builder.Build();

app.UseMiddleware<GlobalResponseMiddleware>();

app.MapOpenApi();

app.MapScalarApiReference(options =>
{
    options.Title = "Athena Identity API";
    options.Theme = ScalarTheme.Purple;
});

if (!app.Environment.IsEnvironment("Testing"))
    AppDbSeeder.ApplySeeds(app.Services);

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
