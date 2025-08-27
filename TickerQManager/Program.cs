using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TickerQ.Dashboard.DependencyInjection;
using TickerQ.DependencyInjection;
using TickerQ.EntityFrameworkCore.DependencyInjection;
using TickerQManager;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Host=localhost;Port=5432;Database=mytestdb;Username=postgres;Password=data123;";

builder.Services.AddTickerQ(opt =>
{
    opt.SetMaxConcurrency(maxConcurrency: Environment.ProcessorCount * 2);

    opt.UpdateMissedJobCheckDelay(timeSpan: TimeSpan.FromMinutes(5));


    opt.SetInstanceIdentifier("TickerQ");

    opt.AddOperationalStore(efOpt =>
    {
        efOpt.UseNpgsql(connectionString);
        efOpt.UseModelCustomizerForMigrations();
        efOpt.CancelMissedTickersOnApplicationRestart();
    });


    opt.AddDashboard(basePath: "/tickerq-dashboard");
    opt.AddDashboardBasicAuth();
});

var app = builder.Build();


app.UseTickerQ();


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MyDbContext>();
    context.Database.EnsureCreated();
}

app.Run();
