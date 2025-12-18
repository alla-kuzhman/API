using AdBannerAPI.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdBannerAPI.Repositories
{
    public interface ICampaignRepository : IRepository<Campaign>
    {
        Task<IEnumerable<Campaign>> GetCampaignsByClientIdAsync(int clientId);
        Task<IEnumerable<Campaign>> GetActiveCampaignsAsync(DateTime currentDate);
        Task<IEnumerable<Campaign>> GetCampaignsByBudgetRangeAsync(decimal minBudget, decimal maxBudget);
    }
}