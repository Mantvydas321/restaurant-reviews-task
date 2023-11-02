using Microsoft.EntityFrameworkCore;
using RestaurantReviews.DataBase;
using RestaurantReviews.Services;

namespace RestaurantReviews
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			builder.Services.AddDbContext<DatabaseContext>(options =>
				options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
			);

			// Add services to the container.
			builder.Services.AddControllers();
			builder.Services.AddRazorPages();
			builder.Services.AddTransient<IRestaurantServices, RestaurantServices>();
			builder.Services.AddTransient<IReviewServices, ReviewService>();

			var app = builder.Build();

			// Create and migrate database
			using (var serviceScope = app.Services.CreateScope())
			{
				var context = serviceScope.ServiceProvider.GetRequiredService<DatabaseContext>();
				context.Database.Migrate();
			}

			// Configure the HTTP request pipeline.
			if (!app.Environment.IsDevelopment())
			{
				app.UseExceptionHandler("/Error");
			}

			app.UseStaticFiles();

			app.UseRouting();

			app.UseAuthorization();

			app.MapControllers();

			app.MapRazorPages();

			app.Run();
		}
	}
}