using RestaurantReviews.DataBase;

namespace RestaurantReviews.Services
{
	public interface IRestaurantServices
	{
		public void Create(string name, string website, string phone, string address1, string address2, string zipcode, string city);
		public RestaurantEntity? GetById(int id);

		public List<RestaurantEntity> GetRestaurants();
	}
}
