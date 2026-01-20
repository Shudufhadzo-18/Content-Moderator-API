using ContentModeratorAPI.Models;
using Microsoft.EntityFrameworkCore;
namespace ContentModeratorAPI.Data
{
	public class ApplicationDbContext : DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
			: base(options) { }

		public DbSet<ModerationHistory> ModerationHistory { get; set; }
		public DbSet<ModerationLog> ModerationLogs { get; set; }
	}
}
