namespace ContentModeratorAPI.Models
{
	public class ModerationLog
	{
		public int Id { get; set; }
		public string Text { get; set; }          
		public bool IsAllowed { get; set; }       
		public string Categories { get; set; }     
		public double Severity { get; set; }       
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	}
}
