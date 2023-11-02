using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.IdentityModel.Tokens;
using RestaurantReviews.DataBase;
using RestaurantReviews.Services;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Reflection.Emit;

namespace RestaurantReviews.Pages;

public class RestaurantModel : PageModel
{
	private ILogger<RestaurantModel> _logger;
	private readonly IReviewServices _reviewServices;
	private IRestaurantServices _restaurantServices;

	[BindProperty(SupportsGet = true)]
	public int? Id { get; set; }
	[BindProperty]
	[Required]
	[MinLength(1)]
	[MaxLength(100)]
	public string Name { get; set; }
	[BindProperty]
	public int Rating { get; set; }
	[BindProperty]
	[Required]
	[MinLength(1)]
	[MaxLength(1000)]
	public string Message { get; set; }
	[BindProperty]
	public RestaurantEntity? Restaurant { get; set; }

	public RestaurantModel(IReviewServices reviewServices, ILogger<RestaurantModel> logger, IRestaurantServices restaurantServices)
	{
		_restaurantServices = restaurantServices;
		_reviewServices = reviewServices;
		_logger = logger;
	}

	public void OnGet()
	{
		_logger.LogInformation("onget {Id}", Id);
		if (Id != null)
		{
			Restaurant = _restaurantServices.GetById((int)Id);
		}
	}


	public void OnPost()
	{
		_logger.LogInformation("onpost {Id} {Name} {Review} {Message}", Id, Name, Rating, Message);
		if (Id != null)
		{
			Restaurant = _restaurantServices.GetById((int)Id);
		}
		_logger.LogInformation("Restaurant: {Restaurant}", Restaurant);

		if (Restaurant != null)
		{
			if (ModelState.IsValid)
			{
				_reviewServices.Create(Name, Rating, Message, Restaurant);
			}
			else
			{
				_logger.LogError("Invalid form data");
			}
			Restaurant = _restaurantServices.GetById((int)Id);
		}
	}
}
