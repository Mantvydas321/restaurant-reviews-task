namespace RestaurantReviews.DataBase
{
	public class ReviewEntity
	{
		public int Id { get; set; }
		public string? Name { get; set; }
		public string? Message { get; set; }
		public int Review { get; set;}
		public int RestaurantId { get; set; }
		public RestaurantEntity Restaurant { get; set; }
	}
}
