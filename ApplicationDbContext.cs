using Microsoft.EntityFrameworkCore;
using Store.Models;
namespace Store.Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options) {
    public DbSet<OliveOil> Products => Set<OliveOil>();
    protected override void OnModelCreating(ModelBuilder builder) {
        builder.Entity<OliveOil>().HasData(
            new OliveOil { Id=1, Name="Extra Virgin Olive Oil", Category="Extra Virgin", VolumeMl=500, Price=1800, Stock=25 },
            new OliveOil { Id=2, Name="Virgin Olive Oil", Category="Virgin", VolumeMl=250, Price=950, Stock=15 });
    }
}
