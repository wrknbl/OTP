using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OTP.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<DataContext>
    {
        public DataContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<DataContext>();

            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=PolyclinicDb;Username=postgres;Password=Maxim2007");

            return new DataContext(optionsBuilder.Options);
        }
    }
}