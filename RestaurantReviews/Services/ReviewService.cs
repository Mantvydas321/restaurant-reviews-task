using RestaurantReviews.DataBase;

namespace RestaurantReviews.Services;

public class ReviewService : IReviewServices
{
	private readonly DatabaseContext _context;

	public ReviewService(DatabaseContext context)
	{
		_context = context;
	}

	public void Create(string name, int review, string message, RestaurantEntity restaurant)
	{
		ReviewEntity entity = new ReviewEntity();
		entity.Name = name;
		entity.Review = review;
		entity.Message = message;
		entity.RestaurantId = (int)restaurant.Id;
		entity.Restaurant = restaurant;
		_context.Reviews.Add(entity);
		_context.SaveChanges();
	}
	public List<ReviewEntity> GetReviews(RestaurantEntity restaurant)
	{
		return _context.Reviews.Where(e => e.RestaurantId == restaurant.Id).ToList();
	}
	/*public double GetRestaurantScore(RestaurantEntity restaurant)
	{
		return _context.Reviews.Where(e => e.RestaurantId == restaurant.Id).Average(e => e.Review);
	}*/
}
