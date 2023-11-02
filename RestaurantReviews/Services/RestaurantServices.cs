using Microsoft.EntityFrameworkCore;
using RestaurantReviews.DataBase;

namespace RestaurantReviews.Services;

public class RestaurantServices : IRestaurantServices
{
	private readonly DatabaseContext _context;

	public RestaurantServices(DatabaseContext context)
	{
		_context = context;
	}

	public RestaurantEntity? GetById(int id)
	{
		RestaurantEntity? restaurant = _context.Restaurants.Include(e => e.Reviews).FirstOrDefault(e => e.Id == id);
		if (restaurant != null && restaurant.Reviews.Count > 0) 
		{
			restaurant.AverageScore = restaurant.Reviews.Average(e => e.Review);		
		}
		return restaurant;
	}

	public void Create(string name, string website, string phone, string address1, string address2, string zipcode, string city, byte[]? image)
	{
		RestaurantEntity entity = new RestaurantEntity();
		entity.Name = name;
		entity.Website = website;
		entity.Phone = phone;
		entity.Address1 = address1;
		entity.Address2 = address2;
		entity.ZipCode = zipcode;
		entity.City = city;
		entity.Image = image;
		_context.Restaurants.Add(entity);
		_context.SaveChanges();
	}
	public List<RestaurantEntity> GetRestaurants()
	{
		List<RestaurantEntity> restaurants = _context.Restaurants.Include(e => e.Reviews).ToList();

		foreach(RestaurantEntity entity in restaurants)
		{
			if(entity.Reviews.Count > 0)
			{
				entity.AverageScore = entity.Reviews.Average(e => e.Review);
			}
		}
		return restaurants;
	}
}
