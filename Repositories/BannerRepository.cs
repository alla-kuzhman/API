using Microsoft.EntityFrameworkCore;
using AdBannerAPI.Data;
using AdBannerAPI.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdBannerAPI.Repositories
{
    public class BannerRepository : IBannerRepository
    {
        private readonly AppDbContext _context;

        public BannerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Banner>> GetAllAsync()
        {
            return await _context.Banners
                .Include(b => b.Campaign)
                .ToListAsync();
        }

        public async Task<Banner> GetByIdAsync(int id)
        {
            return await _context.Banners
                .Include(b => b.Campaign)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<Banner> AddAsync(Banner banner)
        {
            await _context.Banners.AddAsync(banner);
            await _context.SaveChangesAsync();
            return banner;
        }

        public async Task<Banner> UpdateAsync(Banner banner)
        {
            _context.Entry(banner).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return banner;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var banner = await _context.Banners.FindAsync(id);
            if (banner == null)
                return false;

            _context.Banners.Remove(banner);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<Banner>> GetBannersByCampaignIdAsync(int campaignId)
        {
            return await _context.Banners
                .Where(b => b.CampaignId == campaignId)
                .Include(b => b.Campaign)
                .ToListAsync();
        }

        public async Task<IEnumerable<Banner>> GetBannersBySizeAsync(int width, int height)
        {
            return await _context.Banners
                .Where(b => b.Width == width && b.Height == height)
                .Include(b => b.Campaign)
                .ToListAsync();
        }

        public async Task<IEnumerable<Banner>> GetTopBannersByViewsAsync(int count)
        {
            return await _context.Banners
                .OrderByDescending(b => b.Views)
                .Take(count)
                .Include(b => b.Campaign)
                .ToListAsync();
        }

        public async Task<IEnumerable<Banner>> GetTopBannersByClicksAsync(int count)
        {
            return await _context.Banners
                .OrderByDescending(b => b.Clicks)
                .Take(count)
                .Include(b => b.Campaign)
                .ToListAsync();
        }

        public async Task IncrementViewsAsync(int bannerId)
        {
            var banner = await _context.Banners.FindAsync(bannerId);
            if (banner != null)
            {
                banner.Views++;
                await _context.SaveChangesAsync();
            }
        }
        public async Task IncrementClicksAsync(int bannerId)
        {
            var banner = await _context.Banners.FindAsync(bannerId);
            if (banner != null)
            {
                banner.Clicks++;
                await _context.SaveChangesAsync();
            }
        }
    }
}