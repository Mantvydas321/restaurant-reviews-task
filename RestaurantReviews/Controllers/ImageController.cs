using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RestaurantReviews.DataBase;
using RestaurantReviews.Services;
using System.IO;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection.PortableExecutable;

namespace RestaurantReviews.Controllers;

[Route("image")]
[ApiController]
public class ImageController : ControllerBase
{
	ILogger<ImageController> _logger;
	IRestaurantServices _services;

	public ImageController(ILogger<ImageController> logger, IRestaurantServices services)
	{
		_logger = logger;
		_services = services;
	}

	[HttpGet("{restaurantId}")]
	public IActionResult GetImage([FromRoute]int restaurantId)
	{
		_logger.LogInformation(restaurantId.ToString());
		RestaurantEntity? restaurant = _services.GetById(restaurantId);
		if (restaurant == null || restaurant.Image == null)
		{
			return NotFound();
		}
		Response.Headers.CacheControl = "private, max-age=2629746";
		return File(restaurant.Image, "image/x-png");
	}
}
