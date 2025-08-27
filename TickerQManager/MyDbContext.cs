using Microsoft.EntityFrameworkCore;
using TickerQ.EntityFrameworkCore.Configurations;

namespace TickerQManager
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

           
            builder.ApplyConfiguration(new TimeTickerConfigurations());
            builder.ApplyConfiguration(new CronTickerConfigurations());
            builder.ApplyConfiguration(new CronTickerOccurrenceConfigurations());

         
            builder.ApplyConfigurationsFromAssembly(typeof(TimeTickerConfigurations).Assembly);
            builder.ApplyConfigurationsFromAssembly(typeof(CronTickerConfigurations).Assembly);
            builder.ApplyConfigurationsFromAssembly(typeof(CronTickerOccurrenceConfigurations).Assembly);
        }
    }
}
