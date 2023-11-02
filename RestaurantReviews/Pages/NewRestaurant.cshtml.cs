using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using RestaurantReviews.Services;
using System.ComponentModel.DataAnnotations;

namespace RestaurantReviews.Pages
{
    public class NewRestaurantModel : PageModel
    {
		private ILogger<NewRestaurantModel> _logger;
		private IRestaurantServices _restaurantServices;

		public NewRestaurantModel(IRestaurantServices restaurantServices, ILogger<NewRestaurantModel> logger)
		{
			_restaurantServices = restaurantServices;
			_logger = logger;
		}

		[BindProperty]
        [Required]
        [MinLength(1)]
        [MaxLength(100)]
        public string Name { get; set; }

		[BindProperty]
		public string? Website { get; set; }

		[BindProperty]
		public string? Phone { get; set; }

		[BindProperty]
		[Required]
		[MinLength(1)]
		[MaxLength(100)]
		public string Address1 { get; set; }

		[BindProperty]
		[MinLength(1)]
		[MaxLength(100)]
		public string? Address2 { get; set; }

		[BindProperty]
		[Required]
		[MinLength(4)]
		[MaxLength(4)]
		public string ZipCode { get; set; }

		[BindProperty]
		[Required]
		[MinLength(1)]
		[MaxLength(100)]
		public string City { get; set; }

		public void OnPost()
		{
			if (!ModelState.IsValid)
			{
				_logger.LogError("invalid");
				foreach(var error in ModelState.Values)
				{
					foreach(var item in error.Errors)
					{
						_logger.LogInformation(item.ErrorMessage);
					}
				}
				return;
			}
			_restaurantServices.Create(Name, Website, Phone, Address1, Address2, ZipCode, City);
		}
    }
}
