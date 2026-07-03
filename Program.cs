using NLog;
using NLog.Web;

var logger = LogManager.Setup().LoadConfigurationFromFile("nlog.config").GetCurrentClassLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Logging.ClearProviders();
    builder.Host.UseNLog();

    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new() { Title = "MT103 Message API", Version = "v1" });
    });

    builder.Services.AddSingleton<SqliteConnectionFactory>();
    builder.Services.AddSingleton<Repository>();
    builder.Services.AddSingleton<MT103Parser>();

    var app = builder.Build();

    app.Services.GetRequiredService<SqliteConnectionFactory>().EnsureSchema();

    app.UseSwagger();
    app.UseSwaggerUI();

    app.UseAuthorization(); 
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    logger.Error(ex, "Application stopped due to exception");
    throw;
}
finally
{
    LogManager.Shutdown();
}