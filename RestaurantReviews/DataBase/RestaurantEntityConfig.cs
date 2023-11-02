using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RestaurantReviews.DataBase;

public class RestaurantEntityConfig : IEntityTypeConfiguration<RestaurantEntity>
{
	public void Configure(EntityTypeBuilder<RestaurantEntity> builder)
	{
		builder.ToTable("Restaurants");

		builder.HasKey(e => e.Id);
		
		builder.Property(e => e.Id).ValueGeneratedOnAdd().UseIdentityColumn();

		builder.Property(e => e.Name).IsRequired();

		builder.Property(e => e.Address1).IsRequired();

		builder.Property(e => e.ZipCode).IsRequired();
			
		builder.Property(e => e.City).IsRequired();

		builder.Ignore(e => e.AverageScore);

		builder
			.HasMany<ReviewEntity>(e => e.Reviews)
			.WithOne(e => e.Restaurant)
			.HasForeignKey(e => e.RestaurantId)
			.IsRequired();
	}
}
