using ContentModeratorAPI.Models;


namespace ContentModeratorAPI.Repositories
{
	public interface IModerationLogRepository
	{
		Task AddAsync(ModerationLog log);
		Task<List<ModerationLog>> GetAllAsync();
		Task<int> CountAsync();
	}
}
