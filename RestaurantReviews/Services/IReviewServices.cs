using RestaurantReviews.DataBase;

namespace RestaurantReviews.Services
{
	public interface IReviewServices
	{
		public void Create(string name, int review, string message, RestaurantEntity restaurant);

		public List<ReviewEntity> GetReviews(RestaurantEntity restaurant);

		//public double GetRestaurantScore(RestaurantEntity restaurant);
	}
}
