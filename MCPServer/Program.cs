using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.Sources.Clear();
builder.Configuration
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddUserSecrets<Program>();
    //.AddEnviromentVariables();

//var ApiKey = builder.Configuration[];
var baseUrl = builder.Configuration["API_URL"];
//var workspace = builder.Configuration[];
//var ProjectId = builder.Configuration[];

if(string.IsNullOrEmpty(baseUrl))
throw new InvalidOperationException("Database is missing from config.");