using Microsoft.EntityFrameworkCore;
using AdBannerAPI.Data;
using AdBannerAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdBannerAPI.Repositories
{
    public class CampaignRepository : ICampaignRepository
    {
        private readonly AppDbContext _context;

        public CampaignRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Campaign>> GetAllAsync()
        {
            return await _context.Campaigns
                .Include(c => c.Client)
                .Include(c => c.Banners)
                .ToListAsync();
        }

        public async Task<Campaign> GetByIdAsync(int id)
        {
            return await _context.Campaigns
                .Include(c => c.Client)
                .Include(c => c.Banners)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Campaign> AddAsync(Campaign campaign)
        {
            await _context.Campaigns.AddAsync(campaign);
            await _context.SaveChangesAsync();
            return campaign;
        }

        public async Task<Campaign> UpdateAsync(Campaign campaign)
        {
            _context.Entry(campaign).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return campaign;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var campaign = await _context.Campaigns.FindAsync(id);
            if (campaign == null)
                return false;

            _context.Campaigns.Remove(campaign);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<Campaign>> GetCampaignsByClientIdAsync(int clientId)
        {
            return await _context.Campaigns
                .Where(c => c.ClientId == clientId)
                .Include(c => c.Client)
                .Include(c => c.Banners)
                .ToListAsync();
        }

        public async Task<IEnumerable<Campaign>> GetActiveCampaignsAsync(DateTime currentDate)
        {
            return await _context.Campaigns
                .Where(c => c.StartDate <= currentDate && c.EndDate >= currentDate)
                .Include(c => c.Client)
                .Include(c => c.Banners)
                .ToListAsync();
        }

        public async Task<IEnumerable<Campaign>> GetCampaignsByBudgetRangeAsync(decimal minBudget, decimal maxBudget)
        {
            return await _context.Campaigns
                .Where(c => c.Budget >= minBudget && c.Budget <= maxBudget)
                .Include(c => c.Client)
                .Include(c => c.Banners)
                .ToListAsync();
        }
    }
}