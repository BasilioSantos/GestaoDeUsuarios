using UserApi.Presentation.Bootstrap.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Configurações
builder.AddLoggingConfig();
builder.AddDatabase();
builder.AddDependencies();
builder.AddApiConfig();

var app = builder.Build();

// Middlewares
app.UseAppMiddlewares();
app.UseApplicationStartedLogging();

app.Run();

