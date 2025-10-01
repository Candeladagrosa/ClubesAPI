using ClubesAPI.Data.Interfaces;
using ClubesAPI.Dtos;
using ClubesAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ClubesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClubesController : ControllerBase
    {
        private readonly IClubRepository _repo;
        private readonly IMapper _mapper;
        public ClubesController(IClubRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        // GET: api/clubes
        [HttpGet]
        [AllowAnonymous] // público
        public async Task<IActionResult> GetAll()
        {
            var clubes = await _repo.GetAllAsync();
            return Ok(_mapper.Map<List<ClubDto>>(clubes));
        }

        // GET: api/clubes/5
        [HttpGet("{id}")]
        [AllowAnonymous] // público
        public async Task<IActionResult> GetById(int id)
        {
            var club = await _repo.GetByIdAsync(id);
            if (club == null)
                return NotFound(new { message = $"No existe el club con id {id}" });

            return Ok(_mapper.Map<ClubDto>(club));
        }

        // POST: api/clubes
        [HttpPost]
        [Authorize] // protegido con JWT
        public async Task<IActionResult> Create(CreateClubDto dto)
        {
            // 🔹 Validaciones básicas
            if (dto.CantidadSocios < 0)
                return BadRequest(new { message = "CantidadSocios no puede ser negativa" });

            if (dto.CantidadTitulos < 0)
                return BadRequest(new { message = "CantidadTitulos no puede ser negativa" });

            if (dto.FechaFundacion > DateTime.UtcNow)
                return BadRequest(new { message = "FechaFundacion no puede ser futura" });

            // Crear club
            var club = _mapper.Map<Club>(dto);
            var newId = await _repo.CreateAsync(club);
            club.ClubId = newId;

            return CreatedAtAction(nameof(GetById), new { id = newId }, _mapper.Map<ClubDto>(club));
        }

        // PUT: api/clubes/5
        [HttpPut("{id}")]
        [Authorize] // protegido con JWT
        public async Task<IActionResult> Update(int id, UpdateClubDto dto)
        {
            // 🔹 Validaciones básicas
            if (dto.CantidadSocios < 0)
                return BadRequest(new { message = "CantidadSocios no puede ser negativa" });

            if (dto.CantidadTitulos < 0)
                return BadRequest(new { message = "CantidadTitulos no puede ser negativa" });

            if (dto.FechaFundacion > DateTime.UtcNow)
                return BadRequest(new { message = "FechaFundacion no puede ser futura" });

            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                return NotFound(new { message = $"No existe el club con id {id}" });

            var updatedClub = _mapper.Map(dto, existing);
            var updated = await _repo.UpdateAsync(id, updatedClub);
            if (!updated)
                return StatusCode(500, new { message = "No se pudo actualizar el club" });

            return NoContent();
        }

        // DELETE (opcional): api/clubes/5
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                return NotFound(new { message = $"No existe el club con id {id}" });

            var deleted = await _repo.DeleteAsync(id);
            if (!deleted)
                return StatusCode(500, new { message = "No se pudo eliminar el club" });

            return NoContent();
        }
    }
}
