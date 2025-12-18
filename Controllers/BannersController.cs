using Microsoft.AspNetCore.Mvc;
using AdBannerAPI.Models;
using AdBannerAPI.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdBannerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BannersController : ControllerBase
    {
        private readonly IBannerRepository _bannerRepository;

        public BannersController(IBannerRepository bannerRepository)
        {
            _bannerRepository = bannerRepository;
        }

        // GET: api/Banners
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Banner>>> GetBanners()
        {
            var banners = await _bannerRepository.GetAllAsync();
            return Ok(banners);
        }

        // GET: api/Banners/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Banner>> GetBanner(int id)
        {
            var banner = await _bannerRepository.GetByIdAsync(id);
            if (banner == null)
            {
                return NotFound();
            }
            return Ok(banner);
        }

        // POST: api/Banners
        [HttpPost]
        public async Task<ActionResult<Banner>> PostBanner(Banner banner)
        {
            var createdBanner = await _bannerRepository.AddAsync(banner);
            return CreatedAtAction(nameof(GetBanner), new { id = createdBanner.Id }, createdBanner);
        }

        // PUT: api/Banners/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBanner(int id, Banner banner)
        {
            if (id != banner.Id)
            {
                return BadRequest();
            }

            var existingBanner = await _bannerRepository.GetByIdAsync(id);
            if (existingBanner == null)
            {
                return NotFound();
            }

            await _bannerRepository.UpdateAsync(banner);
            return NoContent();
        }

        // DELETE: api/Banners/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBanner(int id)
        {
            var deleted = await _bannerRepository.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }

        // Дополнительные методы

        // GET: api/Banners/campaign/5
        [HttpGet("campaign/{campaignId}")]
        public async Task<ActionResult<IEnumerable<Banner>>> GetBannersByCampaign(int campaignId)
        {
            var banners = await _bannerRepository.GetBannersByCampaignIdAsync(campaignId);
            return Ok(banners);
        }

        // GET: api/Banners/size/300/250
        [HttpGet("size/{width}/{height}")]
        public async Task<ActionResult<IEnumerable<Banner>>> GetBannersBySize(int width, int height)
        {
            var banners = await _bannerRepository.GetBannersBySizeAsync(width, height);
            return Ok(banners);
        }

        // GET: api/Banners/top/views/5
        [HttpGet("top/views/{count}")]
        public async Task<ActionResult<IEnumerable<Banner>>> GetTopBannersByViews(int count)
        {
            var banners = await _bannerRepository.GetTopBannersByViewsAsync(count);
            return Ok(banners);
        }

        // GET: api/Banners/top/clicks/5
        [HttpGet("top/clicks/{count}")]
        public async Task<ActionResult<IEnumerable<Banner>>> GetTopBannersByClicks(int count)
        {
            var banners = await _bannerRepository.GetTopBannersByClicksAsync(count);
            return Ok(banners);
        }

        // POST: api/Banners/5/increment-views
        [HttpPost("{id}/increment-views")]
        public async Task<IActionResult> IncrementViews(int id)
        {
            await _bannerRepository.IncrementViewsAsync(id);
            return NoContent();
        }

        // POST: api/Banners/5/increment-clicks
        [HttpPost("{id}/increment-clicks")]
        public async Task<IActionResult> IncrementClicks(int id)
        {
            await _bannerRepository.IncrementClicksAsync(id);
            return NoContent();
        }
    }
}