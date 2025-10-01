using AutoMapper;
using ClubesAPI.Data.Interfaces;
using ClubesAPI.Dtos;
using ClubesAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ClubesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SociosController : ControllerBase
    {
        private readonly ISocioRepository _repo;
        private readonly IClubRepository _clubRepo;
        private readonly IMapper _mapper;

        public SociosController(ISocioRepository repo, IClubRepository clubRepo, IMapper mapper)
        {
            _repo = repo;
            _clubRepo = clubRepo;
            _mapper = mapper;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var socios = await _repo.GetAllAsync();
            return Ok(_mapper.Map<List<SocioDto>>(socios));
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var s = await _repo.GetByIdAsync(id);
            if (s == null) return NotFound();
            return Ok(_mapper.Map<SocioDto>(s));
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(CreateSocioDto dto)
        {
            // 🔹 Validaciones
            if (dto.CantidadAsistencias < 0)
                return BadRequest(new { message = "CantidadAsistencias no puede ser negativa" });

            if (dto.FechaAsociado < dto.FechaNacimiento)
                return BadRequest(new { message = "FechaAsociado debe ser posterior a la FechaNacimiento" });

            if (dto.FechaNacimiento > DateTime.UtcNow)
                return BadRequest(new { message = "FechaNacimiento inválida" });

            // Validar club
            var club = await _clubRepo.GetByIdAsync(dto.ClubId);
            if (club == null)
                return BadRequest(new { message = "ClubId inexistente" });

            try
            {
                var s = _mapper.Map<Socio>(dto);
                var id = await _repo.CreateAsync(s);
                s.SocioId = id;
                return CreatedAtAction(nameof(GetById), new { id }, _mapper.Map<SocioDto>(s));
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return BadRequest(new { message = "DNI duplicado" });
            }
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, UpdateSocioDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            if (dto.CantidadAsistencias < 0)
                return BadRequest(new { message = "CantidadAsistencias no puede ser negativa" });

            if (dto.FechaAsociado < dto.FechaNacimiento)
                return BadRequest(new { message = "FechaAsociado debe ser posterior a la FechaNacimiento" });

            if (dto.FechaNacimiento > DateTime.UtcNow)
                return BadRequest(new { message = "FechaNacimiento inválida" });

            var club = await _clubRepo.GetByIdAsync(dto.ClubId);
            if (club == null)
                return BadRequest(new { message = "ClubId inexistente" });

            try
            {
                var s = _mapper.Map<Socio>(dto);
                var updated = await _repo.UpdateAsync(id, s);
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
