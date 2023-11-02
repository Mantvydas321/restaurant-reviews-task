using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace RestaurantReviews.DataBase
{
	public class DatabaseContext : DbContext
	{
		public DbSet<RestaurantEntity> Restaurants { get; set; }
		public DbSet<ReviewEntity> Reviews { get; set; }

		public DatabaseContext(DbContextOptions options) : base(options) { }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.ApplyConfigurationsFromAssembly(typeof(RestaurantEntityConfig).Assembly);
		}
	}
}
