using System.Text.Json;
using LXGaming.Common.Serilog;
using LXGaming.Configuration.File.Json;
using LXGaming.Configuration.Hosting;
using LXGaming.CursedAnalytics.Configuration;
using LXGaming.CursedAnalytics.Configuration.Categories;
using LXGaming.CursedAnalytics.Storage;
using LXGaming.Hosting.Generated;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Quartz;
using Serilog;
using Serilog.Events;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.ControlledBy(new EnvironmentLoggingLevelSwitch(LogEventLevel.Verbose, LogEventLevel.Debug))
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
    .MinimumLevel.Override("Quartz", LogEventLevel.Information)
    .MinimumLevel.Override("Quartz.Core.ErrorLogger", LogEventLevel.Fatal)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        Path.Combine("logs", "app-.log"),
        fileSizeLimitBytes: 20 * 1024 * 1024, // 20 MB
        buffered: true,
        flushToDiskInterval: TimeSpan.FromSeconds(1),
        rollingInterval: RollingInterval.Day,
        rollOnFileSizeLimit: true,
        retainedFileCountLimit: 28,
        retainedFileTimeLimit: TimeSpan.FromDays(14))
    .CreateBootstrapLogger();

Log.Information("Initialising...");

try {
    var configuration = await JsonFileConfiguration<Config>.LoadAsync(new JsonFileConfigurationOptions {
        Options = new JsonSerializerOptions {
            WriteIndented = true
        }
    });

    var builder = Host.CreateApplicationBuilder(args);
    builder.Services.AddConfiguration(configuration);
    builder.Services.AddSerilog();

    builder.Services.AddDbContextPool<StorageContext>(optionsBuilder => {
        var connectionString = configuration.Value!.ConnectionStrings["StorageContext"];
        optionsBuilder.UseNpgsql(connectionString, contextOptionsBuilder => {
            contextOptionsBuilder.EnableRetryOnFailure();
        });
    });
    builder.Services.AddHostedService<StorageService>();

    builder.Services.AddQuartz(configurator => {
        var category = configuration.Value!.QuartzCategory;
        if (category.MaxConcurrency <= 0) {
            Log.Warning("MaxConcurrency is out of bounds. Resetting to {Value}", QuartzCategory.DefaultMaxConcurrency);
            category.MaxConcurrency = QuartzCategory.DefaultMaxConcurrency;
        }

        configurator.UseDefaultThreadPool(category.MaxConcurrency);
    });
    builder.Services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);

    builder.Services.AddAllServices();

    var host = builder.Build();

    await host.RunAsync();
    return 0;
} catch (HostAbortedException ex) when (ex.Source == "Microsoft.EntityFrameworkCore.Design") {
    Log.Information("The host was aborted by Microsoft.EntityFrameworkCore.Design");
    return 0;
} catch (Exception ex) {
    Log.Fatal(ex, "Application failed to initialise");
    return 1;
} finally {
    await Log.CloseAndFlushAsync();
}