namespace ContentModeratorAPI.Models
{
	public class ModerationResponse
	{
		
		public bool IsAllowed { get; set; }
		public string Category { get; set; }
		public double Confidence { get; set; }
		public string Explanation { get; set; }
	}
}
