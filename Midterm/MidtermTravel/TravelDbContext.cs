using MidtermTravel;
using System.Data.Entity;

public class TravelDbContext : DbContext
{
    public TravelDbContext() : base("TravelDbContext")
    {
        Database.SetInitializer(new CreateDatabaseIfNotExists<TravelDbContext>());
    }

    public DbSet<Trip> Trips { get; set; }
}