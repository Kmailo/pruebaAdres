using System.Reflection;
using GestorAdquisiciones.Api.Filters;
using Serilog;
using ApiActivacionesCredito.Infrastructure.Extensions;
using GestorAdquisiciones.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

const string TITLE = "Data Importer API";
const string DEFINITION = "APLICATIVOS AGAVAL";
var config = builder.Configuration;
var env = builder.Environment;

builder.Services.AddHttpClient();
builder.Services.AddControllers(opts =>
{
    opts.Filters.Add(typeof(AppExceptionFilterAttribute));
    opts.Filters.Add(typeof(ValidateAttribute));
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTodo",
        policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = TITLE});
}
);
builder.Services.AddDbContext<PersistenceContext>(options =>
{
    options.UseInMemoryDatabase("AdquisicionesDB");
});

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.Load("GestorAdquisiciones.Application")));
builder.Services.AddServices();
builder.Services.AddHttpLogging(o => { });
builder.Services.AddLogging(loggingBuilder => loggingBuilder.AddSerilog(dispose: true));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.SwaggerEndpoint(config["Swagger:RutaBase"], DEFINITION));
}

app.Use(async (context, next) =>
{
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    await next();
});

app.UseHttpsRedirection();
app.UseCors("PermitirTodo");
app.MapControllers();

await app.RunAsync();
