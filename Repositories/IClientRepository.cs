using AdBannerAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdBannerAPI.Repositories
{
    public interface IClientRepository : IRepository<Client>
    {
        Task<IEnumerable<Client>> GetClientsByEmailAsync(string email);
        Task<IEnumerable<Client>> GetClientsByNameAsync(string name);
    }
}