
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TypeLearn.Models;
using TypeLearnDesktopApp.Data;
using TypeLearnDesktopApp.Models;

namespace TypeLearnDesktopApp.Services
{
    public class PracticeLibraryService
    {
        public async Task<List<PracticeCategory>> GetCategoriesAsync()
        {
            using var context = new AppDbContext();

            return await context.PracticeCategories
                .AsNoTracking()
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
        }

        public async Task<List<Passage>> GetPassagesAsync(
            int? categoryId = null,
            string? difficulty = null)
        {
            using var context = new AppDbContext();

            var query = context.Passages
                .AsNoTracking()
                .Include(p => p.Category)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(
                    p => p.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(difficulty) &&
                difficulty != "All")
            {
                query = query.Where(
                    p => p.DifficultyLevel == difficulty);
            }

            return await query
                .OrderBy(p => p.Title)
                .ToListAsync();
        }

        public async Task<Passage?> GetPassageByIdAsync(int passageId)
        {
            using var context = new AppDbContext();

            return await context.Passages
                .AsNoTracking()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.PassageId == passageId);
        }
    }
}
