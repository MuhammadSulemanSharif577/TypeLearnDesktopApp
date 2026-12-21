
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TypeLearnDesktopApp.Data;
using TypeLearnDesktopApp.Models;

namespace TypeLearnDesktopApp.Services
{
    public class TypingHistoryService
    {
        public async Task SaveSessionAsync(TypingSession session)
        {
            using var context = new AppDbContext();

            await context.TypingSessions.AddAsync(session);

            await context.SaveChangesAsync();
        }

        public async Task<List<TypingSession>> GetUserSessionsAsync(
            int userId)
        {
            using var context = new AppDbContext();

            return await context.TypingSessions
                .AsNoTracking()
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.CompletedAt)
                .ToListAsync();
        }
    }
}
