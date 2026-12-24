using Autofac;
using Autofac.Extensions.DependencyInjection;         // for AutofacServiceProviderFactory (the adapter)
using Microsoft.EntityFrameworkCore;
using MiniCrm.Api.Middleware;
using MiniCrm.Application.DependencyInjection;
using MiniCrm.Infrastructure.DependencyInjection; 
using MiniCrm.Infrastructure.Persistence;
using MiniCrm.Infrastructure.Notifications.Options;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter())); // enums travel as "Email" instead of 1 (numbers still accepted)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<MiniCrmDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("MiniCrm")));

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());// the host = the engine that runs the app 
             // "use THIS factory to build all services"
                                       // a new Autofac factory object (no values needed)

builder.Host.ConfigureContainer<ContainerBuilder>(container => container.RegisterModule(new InfrastructureModule()));
       // same host as above 
             // "let me write in Autofac's notebook" (type in < >) 
                               // the notebook, handed to us as a parameter 
                                                  // "add all the rules from this module"  
                                                                          // your module; Autofac will call its Load(...)

builder.Host.ConfigureContainer<ContainerBuilder>(container => container.RegisterModule(new ApplicationModule()));
builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection("Notifications:Smtp"));

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.MapControllers();
app.Run();