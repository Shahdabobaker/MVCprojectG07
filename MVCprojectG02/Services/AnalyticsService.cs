using Microsoft.EntityFrameworkCore;
using MVCprojectG02.Contexts;
using MVCprojectG02.ViewModels;

namespace MVCprojectG02.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly GymDbContext _context;

    public AnalyticsService(GymDbContext context)
    {
        _context = context;
    }

    public async Task<AnalyticsViewModel> GetAnalyticsAsync()
    {
        var now = DateTime.Now;

        return new AnalyticsViewModel
        {
            TotalMembers = await _context.Members.CountAsync(),
            ActiveMembers = await _context.Memberships
                .Where(m => m.StartDate <= now && m.EndDate > now)
                .Select(m => m.MemberId)
                .Distinct()
                .CountAsync(),
            TotalTrainers = await _context.Trainers.CountAsync(),
            UpcomingSessions = await _context.Sessions.CountAsync(s => s.StartDate > now),
            OngoingSessions = await _context.Sessions.CountAsync(s => s.StartDate <= now && s.EndDate > now),
            CompletedSessions = await _context.Sessions.CountAsync(s => s.EndDate <= now)
        };
    }
}