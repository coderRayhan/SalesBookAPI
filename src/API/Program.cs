using API.Extensions;
using Application.Common.Abstractions;
using Infrastructure.Identity;
using Scalar.AspNetCore;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/startup-.txt", rollingInterval: RollingInterval.Day)
    .CreateBootstrapLogger();

const string CORS_POLICY = "Cors-Policy";
var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services));

// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy(CORS_POLICY, builder =>
    {
        builder.WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddWebServices();

var app = builder.Build();

ServiceLocator.ServiceProvider = app.Services;
app.UseSerilogRequestLogging(); // one summary line per HTTP request

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    await app.IdentityInitialiseDatabaseAsync();
    
    //// NSwag generates the OpenAPI document
    //app.UseOpenApi(options =>
    //{
    //    options.Path = "/openapi/{documentName}.json";
    //});

    //// Scalar UI
    //app.MapScalarApiReference(options =>
    //{
    //    options
    //        .WithTitle("API Documentation")
    //        .WithTheme(ScalarTheme.Default)
    //        .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient)
    //        .WithOpenApiRoutePattern("/openapi/{documentName}.json");;
    //});
}
else 
{
    app.UseHsts();
}

// NSwag generates the OpenAPI document
app.UseOpenApi(options =>
{
    options.Path = "/openapi/{documentName}.json";
});
// Scalar UI
app.MapScalarApiReference(options =>
{
    options
        .WithTitle("API Documentation")
        .WithTheme(ScalarTheme.Default)
        .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient)
        .WithOpenApiRoutePattern("/openapi/{documentName}.json"); ;
});

app.UseHttpsRedirection();
app.UseCors(CORS_POLICY);
app.UseStaticFiles();

app.UseAuthentication();
//app.UseRouting();
app.UseAuthorization();

app.MapFallbackToFile("index.html");
app.UseExceptionHandler(options => { });

//need to check
app.Map("/", () => Results.Redirect("/scalar"));

app.MapGet("/guid", () => Guid.NewGuid());

app.MapEndpoints();

app.Run();

