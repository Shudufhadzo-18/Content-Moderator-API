using ContentModeratorAPI.Data;
using ContentModeratorAPI.Models;

using ContentModeratorAPI.Repositories;
using Microsoft.EntityFrameworkCore;
using System;

public class ModerationLogRepository : IModerationLogRepository
{
	private readonly ApplicationDbContext _context;

	public ModerationLogRepository(ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task AddAsync(ModerationLog log)
	{
		_context.ModerationLogs.Add(log);
		await _context.SaveChangesAsync();
	}

	public async Task<List<ModerationLog>> GetAllAsync()
	{
		return await _context.ModerationLogs
			.OrderByDescending(x => x.CreatedAt)
			.ToListAsync();
	}

	public async Task<int> CountAsync()
	{
		return await _context.ModerationLogs.CountAsync();
	}
}