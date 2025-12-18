using Microsoft.AspNetCore.Mvc;
using AdBannerAPI.Models;
using AdBannerAPI.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdBannerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CampaignsController : ControllerBase
    {
        private readonly ICampaignRepository _campaignRepository;

        public CampaignsController(ICampaignRepository campaignRepository)
        {
            _campaignRepository = campaignRepository;
        }

        // GET: api/Campaigns
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Campaign>>> GetCampaigns()
        {
            var campaigns = await _campaignRepository.GetAllAsync();
            return Ok(campaigns);
        }

        // GET: api/Campaigns/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Campaign>> GetCampaign(int id)
        {
            var campaign = await _campaignRepository.GetByIdAsync(id);
            if (campaign == null)
            {
                return NotFound();
            }
            return Ok(campaign);
        }

        // POST: api/Campaigns
        [HttpPost]
        public async Task<ActionResult<Campaign>> PostCampaign(Campaign campaign)
        {
            var createdCampaign = await _campaignRepository.AddAsync(campaign);
            return CreatedAtAction(nameof(GetCampaign), new { id = createdCampaign.Id }, createdCampaign);
        }

        // PUT: api/Campaigns/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCampaign(int id, Campaign campaign)
        {
            if (id != campaign.Id)
            {
                return BadRequest();
            }

            var existingCampaign = await _campaignRepository.GetByIdAsync(id);
            if (existingCampaign == null)
            {
                return NotFound();
            }

            await _campaignRepository.UpdateAsync(campaign);
            return NoContent();
        }

        // DELETE: api/Campaigns/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCampaign(int id)
        {
            var deleted = await _campaignRepository.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }

        // Дополнительные методы
        [HttpGet("client/{clientId}")]
        public async Task<ActionResult<IEnumerable<Campaign>>> GetCampaignsByClient(int clientId)
        {
            var campaigns = await _campaignRepository.GetCampaignsByClientIdAsync(clientId);
            return Ok(campaigns);
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<Campaign>>> GetActiveCampaigns()
        {
            var campaigns = await _campaignRepository.GetActiveCampaignsAsync(DateTime.Now);
            return Ok(campaigns);
        }
    }
}