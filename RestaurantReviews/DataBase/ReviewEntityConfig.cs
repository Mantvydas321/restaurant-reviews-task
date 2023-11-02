using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RestaurantReviews.DataBase
{
	public class ReviewEntityConfig : IEntityTypeConfiguration<ReviewEntity>
	{
		public void Configure(EntityTypeBuilder<ReviewEntity> builder)
		{
			builder.HasKey(e => e.Id);

			builder.Property(e => e.Message).IsRequired();

			builder.Property(e => e.Name).IsRequired();

			builder
				.HasOne<RestaurantEntity>(e => e.Restaurant)
				.WithMany(e => e.Reviews)
				.HasForeignKey(e => e.RestaurantId)
				.IsRequired();
		}
	}
}
