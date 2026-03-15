using JobMarketAPI.DTO;
using JobMarketAPI.Models;
using JobMarketAPI.Repositories;
using JobMarketAPI.Services;
using Microsoft.AspNetCore.Mvc;
using static JobMarketAPI.DTO.JobCreatDto;

namespace JobMarketAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobController : ControllerBase
    {
        private readonly IJobRepository _jobRepsitory;
        private readonly ICustomerRepository _customerRepository;
        private readonly IContractorRepository _contractorRepository;

        public JobController(
            IJobRepository repo,
            ICustomerRepository customerRepository,
            IContractorRepository contractorRepository)
        {
           _jobRepsitory = repo;
            _customerRepository = customerRepository;
            _contractorRepository = contractorRepository;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] JobDetailsDto dto)
        {
            if (dto == null)
                return BadRequest();

            if (dto.DueDate <= dto.StartDate)
                return BadRequest("Due date must be after start date.");

            var job = new Job
            {
                Id = Guid.NewGuid(),
                Description = dto.Description,
                Budget = dto.Budget,
                StartDate = dto.StartDate,
                DueDate = dto.DueDate,
                AcceptedBy = dto.AcceptedBy
            };

            await _jobRepsitory.AddAsync(job);
            await _jobRepsitory.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = job.Id }, job);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var job = await _jobRepsitory.GetByIdAsync(id);

            if (job == null)
                return NotFound();

            return Ok(job);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var jobs = await _jobRepsitory.GetAllAsync();
            return Ok(jobs);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] JobDetailsDto dto)
        {
            var job = await _jobRepsitory.GetByIdAsync(id);

            if (job == null)
                return NotFound();

            job.Description = dto.Description;
            job.Budget = dto.Budget;
            job.StartDate = dto.StartDate;
            job.DueDate = dto.DueDate;

            await _jobRepsitory.UpdateAsync(job);
            await _jobRepsitory.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var job = await _jobRepsitory.GetByIdAsync(id);

            if (job == null)
                return NotFound();

            await _jobRepsitory.DeleteAsync(id);
            await _jobRepsitory.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("customers")]
        public async Task<IActionResult> SearchCustomer([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest("Query cannot be empty.");

            var results = await _customerRepository.GetCustomersAsync(query);
            return Ok(results);
        }

        [HttpGet("contractors")]
        public async Task<IActionResult> SearchContractor([FromQuery] string nameOrId)
        {
            if (string.IsNullOrWhiteSpace(nameOrId))
                return BadRequest("Search cannot be empty.");

            var results = await _contractorRepository.GetContractorsAsync(nameOrId);
            return Ok(results);
        }
    }
}