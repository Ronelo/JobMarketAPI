using JobMarketAPI.DTO;
using JobMarketAPI.Models;
using JobMarketAPI.Repositories;
using Microsoft.AspNetCore.Mvc;
using static JobMarketAPI.DTO.JobOfferDto;

namespace JobMarketAPI.Controllers
{
    public class JobOfferController : Controller
    {
        private readonly IJobOfferRepository _jobOfferRepsitory;

        public JobOfferController(IJobOfferRepository  jobOfferRepository)
        {
           _jobOfferRepsitory = jobOfferRepository;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] JobOfferCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var offer = new JobOffer
            {
                Id = Guid.NewGuid(),
                JobId = dto.JobId,
                ContractorId = dto.ContractorId,
                Price = dto.Price
            };

            await _jobOfferRepsitory.AddAsync(offer);
            await _jobOfferRepsitory.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = offer.Id }, offer);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var offers = await _jobOfferRepsitory.GetAllAsync();
            return Ok(offers);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var offer = await _jobOfferRepsitory.GetByIdAsync(id);
            if (offer == null) return NotFound();
            return Ok(offer);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] JobOfferUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var offer = await _jobOfferRepsitory.GetByIdAsync(id);
            if (offer == null) return NotFound();

            offer.Price = dto.Price;

            await _jobOfferRepsitory.UpdateAsync(offer);
            await _jobOfferRepsitory.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var offer = await _jobOfferRepsitory.GetByIdAsync(id);
            if (offer == null) return NotFound();

            await _jobOfferRepsitory.DeleteAsync(id);
            await _jobOfferRepsitory.SaveChangesAsync();

            return NoContent();
        }
    }
}
