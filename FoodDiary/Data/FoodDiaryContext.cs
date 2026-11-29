using Microsoft.EntityFrameworkCore;
using FoodDiary.Models;

namespace FoodDiary.Data;

public class FoodDiaryContext : DbContext
{
    public FoodDiaryContext(DbContextOptions<FoodDiaryContext> options)
        : base(options) { }

    public DbSet<Meal> Meals => Set<Meal>();

    protected override void OnModelCreating(ModelBuilder b)
    {
              b.Entity<Meal>()
            .HasIndex(x => new { x.DishName, x.Type, x.EatenOn })
            .IsUnique();

    }
}
