using AutoMapper;
using ClubesAPI.Data.Interfaces;
using ClubesAPI.Dtos;
using ClubesAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ClubesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DirigentesController : ControllerBase
    {
        private readonly IDirigenteRepository _repo;
        private readonly IClubRepository _clubRepo;
        private readonly IMapper _mapper;

        public DirigentesController(IDirigenteRepository repo, IClubRepository clubRepo, IMapper mapper)
        {
            _repo = repo;
            _clubRepo = clubRepo;
            _mapper = mapper;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var dirigentes = await _repo.GetAllAsync();
            return Ok(_mapper.Map<List<DirigenteDto>>(dirigentes));
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var d = await _repo.GetByIdAsync(id);
            if (d == null) return NotFound(new { message = $"No existe el dirigente con id {id}" });
            return Ok(_mapper.Map<DirigenteDto>(d));
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(CreateDirigenteDto dto)
        {
            if (dto.FechaNacimiento > DateTime.UtcNow)
                return BadRequest(new { message = "FechaNacimiento inválida" });

            // Validar que exista el Club
            var club = await _clubRepo.GetByIdAsync(dto.ClubId);
            if (club == null)
                return BadRequest(new { message = "ClubId inexistente" });

            try
            {
                var d = _mapper.Map<Dirigente>(dto);
                var id = await _repo.CreateAsync(d);
                d.DirigenteId = id;
                return CreatedAtAction(nameof(GetById), new { id }, _mapper.Map<DirigenteDto>(d));
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return BadRequest(new { message = "DNI duplicado" });
            }
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, UpdateDirigenteDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            if (dto.FechaNacimiento > DateTime.UtcNow)
                return BadRequest(new { message = "FechaNacimiento inválida" });

            var club = await _clubRepo.GetByIdAsync(dto.ClubId);
            if (club == null)
                return BadRequest(new { message = "ClubId inexistente" });

            try
            {
                var d = _mapper.Map<Dirigente>(dto);
                var updated = await _repo.UpdateAsync(id, d);
                if (!updated) return StatusCode(500);
                return NoContent();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return BadRequest(new { message = "DNI duplicado" });
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return StatusCode(500);

            return NoContent();
        }
    }
}
