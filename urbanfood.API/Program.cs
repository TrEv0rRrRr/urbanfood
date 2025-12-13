using urbanfood.API.Shared.Infrastructure.Mediator.Cortex.Configuration;
using urbanfood.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Cortex.Mediator.Commands;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using urbanfood.API.Shared.Infrastructure.Interfaces.ASP.Configuration;
using urbanfood.API.Operations.Domain.Repositories;
using urbanfood.API.Operations.Infrastructure.Persistence.EFC.Repositories;
using urbanfood.API.Operations.Domain.Services;
using urbanfood.API.Operations.Application.Internal.CommandServices;
using urbanfood.API.Operations.Application.Internal.QueryServices;
using Cortex.Mediator.DependencyInjection;
using urbanfood.API.Shared.Domain.Repositories;
using urbanfood.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using urbanfood.API.Logistics.Domain.Repositories;
using urbanfood.API.Logistics.Domain.Services;
using urbanfood.API.Logistics.Application.Internal.CommandServices;
using urbanfood.API.Logistics.Infrastructure.Persistence.EFC.Repositories;
using urbanfood.API.Logistics.Application.Internal.QueryServices;
using urbanfood.API.Logistics.Interfaces.ACL;
using urbanfood.API.Logistics.Application.ACL;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()))
.AddJsonOptions(options => { options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()); });

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (builder.Environment.IsDevelopment())
        options.UseMySQL(connectionString)
            .LogTo(Console.WriteLine, LogLevel.Information)
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors();
    else if (builder.Environment.IsProduction())
        options.UseMySQL(connectionString)
            .LogTo(Console.WriteLine, LogLevel.Error);
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1",
        new OpenApiInfo
        {
            Title = "urbanfood.API",
            Version = "v1",
            Description = "UrbanFood API",
            License = new OpenApiLicense
            {
                Name = "Apache 2.0",
                Url = new Uri("https://www.apache.org/licenses/LICENSE-2.0.html")
            }
        });
});

// Dependency Injection

// Shared BC
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Operations BC
builder.Services.AddScoped<IDeliveryRepository, DeliveryRepository>();
builder.Services.AddScoped<IDeliveryCommandService, DeliveryCommandService>();
builder.Services.AddScoped<IDeliveryQueryService, DeliveryQueryService>();

// Logistics BC
builder.Services.AddScoped<IRiderRepository, RiderRepository>();
builder.Services.AddScoped<IRiderCommandService, RiderCommandService>();
builder.Services.AddScoped<IRiderQueryService, RiderQueryService>();
builder.Services.AddScoped<ILogisticsContextFacade, LogisticsContextFacade>();

// Add Mediator Injection Configuration
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(LoggingCommandBehavior<>));

builder.Services.AddCortexMediator(
    configuration: builder.Configuration,
    handlerAssemblyMarkerTypes: [typeof(Program)], configure: options =>
    {
        options.AddOpenCommandPipelineBehavior(typeof(LoggingCommandBehavior<>));
    });

var app = builder.Build();
// Verify if the database exists and create it if it doesn't
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();

    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();