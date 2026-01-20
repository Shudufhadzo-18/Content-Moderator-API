namespace ContentModeratorAPI.Models
{
	public class ModerationHistory
	{
		public int Id { get; set; }
		public string UserId { get; set; }
		public string Message { get; set; }
		public string Category { get; set; }
		public bool IsAllowed { get; set; }
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	}
}
