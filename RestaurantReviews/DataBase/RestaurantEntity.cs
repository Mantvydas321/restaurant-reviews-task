namespace RestaurantReviews.DataBase
{
	public class RestaurantEntity
	{
		public int? Id { get; set; }
		public string? Name { get; set; }
		public string? Website { get; set; }
		public string? Phone { get; set; }
		public string? Address1 { get; set; }
		public string? Address2 { get; set; }
		public string? ZipCode { get; set; }
		public string? City { get; set; }
		public List<ReviewEntity> Reviews { get; set; } = new List<ReviewEntity>();
		public double AverageScore { get; set; } = 0.0;
		public byte[]? Image { get; set; }
	}
}
