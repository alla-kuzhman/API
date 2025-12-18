using AdBannerAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdBannerAPI.Repositories
{
    public interface IBannerRepository : IRepository<Banner>
    {
        Task<IEnumerable<Banner>> GetBannersByCampaignIdAsync(int campaignId);
        Task<IEnumerable<Banner>> GetBannersBySizeAsync(int width, int height);
        Task<IEnumerable<Banner>> GetTopBannersByViewsAsync(int count);
        Task<IEnumerable<Banner>> GetTopBannersByClicksAsync(int count);
        Task IncrementViewsAsync(int bannerId);
        Task IncrementClicksAsync(int bannerId);
    }
}