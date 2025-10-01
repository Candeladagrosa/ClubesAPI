using Microsoft.Data.SqlClient;
using ClubesAPI.Models;
using ClubesAPI.Data.Interfaces;

namespace ClubesAPI.Data
{
    public class SocioRepository : ISocioRepository
    {
        private readonly string _connectionString;

        public SocioRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public async Task<List<Socio>> GetAllAsync()
        {
            var list = new List<Socio>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT SocioId, Nombre, Apellido, Dni, FechaNacimiento, FechaAsociado, CantidadAsistencias, ClubId FROM dbo.Socio", conn);
            await conn.OpenAsync();
            using var rdr = await cmd.ExecuteReaderAsync();
            while (await rdr.ReadAsync())
            {
                list.Add(Map(rdr));
            }
            return list;
        }

        public async Task<Socio?> GetByIdAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT SocioId, Nombre, Apellido, Dni, FechaNacimiento, FechaAsociado, CantidadAsistencias, ClubId FROM dbo.Socio WHERE SocioId=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            await conn.OpenAsync();
            using var rdr = await cmd.ExecuteReaderAsync();
            if (await rdr.ReadAsync()) return Map(rdr);
            return null;
        }

        public async Task<int> CreateAsync(Socio s)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"
                INSERT INTO dbo.Socio (Nombre, Apellido, Dni, FechaNacimiento, FechaAsociado, CantidadAsistencias, ClubId)
                VALUES (@Nombre, @Apellido, @Dni, @FechaNac, @FechaAsociado, @Asistencias, @ClubId);
                SELECT CAST(SCOPE_IDENTITY() AS INT);", conn);

            cmd.Parameters.AddWithValue("@Nombre", s.Nombre);
            cmd.Parameters.AddWithValue("@Apellido", s.Apellido);
            cmd.Parameters.AddWithValue("@Dni", s.Dni);
            cmd.Parameters.AddWithValue("@FechaNac", s.FechaNacimiento);
            cmd.Parameters.AddWithValue("@FechaAsociado", s.FechaAsociado);
            cmd.Parameters.AddWithValue("@Asistencias", s.CantidadAsistencias);
            cmd.Parameters.AddWithValue("@ClubId", s.ClubId);

            await conn.OpenAsync();
            return (int)await cmd.ExecuteScalarAsync();
        }

        public async Task<bool> UpdateAsync(int id, Socio s)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"
                UPDATE dbo.Socio
                SET Nombre=@Nombre, Apellido=@Apellido, Dni=@Dni, FechaNacimiento=@FechaNac, FechaAsociado=@FechaAsociado, CantidadAsistencias=@Asistencias, ClubId=@ClubId
                WHERE SocioId=@Id", conn);

            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Nombre", s.Nombre);
            cmd.Parameters.AddWithValue("@Apellido", s.Apellido);
            cmd.Parameters.AddWithValue("@Dni", s.Dni);
            cmd.Parameters.AddWithValue("@FechaNac", s.FechaNacimiento);
            cmd.Parameters.AddWithValue("@FechaAsociado", s.FechaAsociado);
            cmd.Parameters.AddWithValue("@Asistencias", s.CantidadAsistencias);
            cmd.Parameters.AddWithValue("@ClubId", s.ClubId);

            await conn.OpenAsync();
            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DELETE FROM dbo.Socio WHERE SocioId=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            await conn.OpenAsync();
            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        private Socio Map(SqlDataReader rdr)
        {
            var socio = new Socio();
            var idxId = rdr.GetOrdinal("SocioId");
            socio.SocioId = rdr.IsDBNull(idxId) ? 0 : rdr.GetInt32(idxId);

            var idxNombre = rdr.GetOrdinal("Nombre");
            socio.Nombre = rdr.IsDBNull(idxNombre) ? string.Empty : rdr.GetValue(idxNombre)?.ToString() ?? string.Empty;

            var idxApellido = rdr.GetOrdinal("Apellido");
            socio.Apellido = rdr.IsDBNull(idxApellido) ? string.Empty : rdr.GetValue(idxApellido)?.ToString() ?? string.Empty;

            var idxDni = rdr.GetOrdinal("Dni");
            socio.Dni = rdr.IsDBNull(idxDni) ? string.Empty : rdr.GetValue(idxDni)?.ToString() ?? string.Empty;

            var idxFechaNac = rdr.GetOrdinal("FechaNacimiento");
            socio.FechaNacimiento = rdr.IsDBNull(idxFechaNac) ? DateTime.MinValue : rdr.GetDateTime(idxFechaNac);

            var idxFechaAsoc = rdr.GetOrdinal("FechaAsociado");
            socio.FechaAsociado = rdr.IsDBNull(idxFechaAsoc) ? DateTime.MinValue : rdr.GetDateTime(idxFechaAsoc);

            var idxAsist = rdr.GetOrdinal("CantidadAsistencias");
            socio.CantidadAsistencias = rdr.IsDBNull(idxAsist) ? 0 : rdr.GetInt32(idxAsist);

            var idxClub = rdr.GetOrdinal("ClubId");
            socio.ClubId = rdr.IsDBNull(idxClub) ? 0 : rdr.GetInt32(idxClub);

            return socio;
        }
    }
}
