using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Identity.Client;
using RestaurantReviews.DataBase;
using RestaurantReviews.Services;

namespace RestaurantReviews.Pages;

public class RestaurantListModel : PageModel
{
	private readonly IRestaurantServices _restaurantServices;
	private readonly IReviewServices _reviewServices;

	public RestaurantListModel(IRestaurantServices restaurantServices, IReviewServices reviewServices)
	{
		_restaurantServices = restaurantServices;
		_reviewServices = reviewServices;
	}
	public List<RestaurantEntity> RestaurantEntities { get; set; } = new List<RestaurantEntity>();
	public void OnGet()
	{
		RestaurantEntities = _restaurantServices.GetRestaurants();
	}
}
