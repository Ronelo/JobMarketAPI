using JobMarketAPI.DTO;
using JobMarketAPI.Models;
using JobMarketAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ContractorController : ControllerBase
{
    private readonly IContractorRepository _repo;

    public ContractorController(IContractorRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var contractors = await _repo.GetAllAsync();
        return Ok(contractors);
    }

    [HttpGet("{id:guid}", Name = "GetContractorById")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var contractor = await _repo.GetByIdAsync(id);

        if (contractor == null)
            return NotFound();

        return Ok(contractor);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ContractorDetailsDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var contractor = new Contractor
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Rating = dto.Rating
        };

        await _repo.AddAsync(contractor);
        await _repo.SaveChangesAsync();

        return CreatedAtRoute("GetContractorById", new { id = contractor.Id }, contractor);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] ContractorDetailsDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var contractor = await _repo.GetByIdAsync(id);
        if (contractor == null)
            return NotFound();

        contractor.Name = dto.Name;
        contractor.Rating = dto.Rating;

        await _repo.UpdateAsync(contractor);
        await _repo.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var contractor = await _repo.GetByIdAsync(id);
        if (contractor == null)
            return NotFound();

        await _repo.DeleteAsync(id);
        await _repo.SaveChangesAsync();

        return NoContent();
    }
}