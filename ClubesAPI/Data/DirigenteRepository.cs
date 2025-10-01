using Microsoft.Data.SqlClient;
using ClubesAPI.Models;
using ClubesAPI.Data.Interfaces;

namespace ClubesAPI.Data
{
    public class DirigenteRepository : IDirigenteRepository
    {
        private readonly string _connectionString;
        public DirigenteRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public async Task<List<Dirigente>> GetAllAsync()
        {
            var list = new List<Dirigente>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT DirigenteId, Nombre, Apellido, Dni, FechaNacimiento, ClubId FROM dbo.Dirigente", conn);
            await conn.OpenAsync();
            using var rdr = await cmd.ExecuteReaderAsync();
            while (await rdr.ReadAsync())
            {
                list.Add(Map(rdr));
            }
            return list;
        }

        public async Task<Dirigente?> GetByIdAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT DirigenteId, Nombre, Apellido, Dni, FechaNacimiento, ClubId FROM dbo.Dirigente WHERE DirigenteId = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            await conn.OpenAsync();
            using var rdr = await cmd.ExecuteReaderAsync();
            if (await rdr.ReadAsync()) return Map(rdr);
            return null;
        }

        public async Task<int> CreateAsync(Dirigente d)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"
                INSERT INTO dbo.Dirigente (Nombre, Apellido, Dni, FechaNacimiento, ClubId)
                VALUES (@Nombre,@Apellido,@Dni,@FechaNac,@ClubId);
                SELECT CAST(SCOPE_IDENTITY() AS INT);", conn);

            cmd.Parameters.AddWithValue("@Nombre", d.Nombre);
            cmd.Parameters.AddWithValue("@Apellido", d.Apellido);
            cmd.Parameters.AddWithValue("@Dni", d.Dni);
            cmd.Parameters.AddWithValue("@FechaNac", d.FechaNacimiento);
            cmd.Parameters.AddWithValue("@ClubId", d.ClubId);

            await conn.OpenAsync();
            return (int)await cmd.ExecuteScalarAsync();
        }

        public async Task<bool> UpdateAsync(int id, Dirigente d)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"
                UPDATE dbo.Dirigente
                SET Nombre=@Nombre, Apellido=@Apellido, Dni=@Dni, FechaNacimiento=@FechaNac, ClubId=@ClubId
                WHERE DirigenteId=@Id", conn);

            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Nombre", d.Nombre);
            cmd.Parameters.AddWithValue("@Apellido", d.Apellido);
            cmd.Parameters.AddWithValue("@Dni", d.Dni);
            cmd.Parameters.AddWithValue("@FechaNac", d.FechaNacimiento);
            cmd.Parameters.AddWithValue("@ClubId", d.ClubId);

            await conn.OpenAsync();
            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DELETE FROM dbo.Dirigente WHERE DirigenteId=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            await conn.OpenAsync();
            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        private Dirigente Map(SqlDataReader rdr)
        {
            // Use ordinals and check for DBNull to avoid exceptions when a column is NULL
            var dirigente = new Dirigente();

            var idxId = rdr.GetOrdinal("DirigenteId");
            dirigente.DirigenteId = rdr.IsDBNull(idxId) ? 0 : rdr.GetInt32(idxId);

            var idxNombre = rdr.GetOrdinal("Nombre");
            dirigente.Nombre = rdr.IsDBNull(idxNombre) ? string.Empty : rdr.GetValue(idxNombre)?.ToString() ?? string.Empty;

            var idxApellido = rdr.GetOrdinal("Apellido");
            dirigente.Apellido = rdr.IsDBNull(idxApellido) ? string.Empty : rdr.GetValue(idxApellido)?.ToString() ?? string.Empty;

            var idxDni = rdr.GetOrdinal("Dni");
            dirigente.Dni = rdr.IsDBNull(idxDni) ? string.Empty : rdr.GetValue(idxDni)?.ToString() ?? string.Empty;

            var idxFecha = rdr.GetOrdinal("FechaNacimiento");
            dirigente.FechaNacimiento = rdr.IsDBNull(idxFecha) ? DateTime.MinValue : rdr.GetDateTime(idxFecha);

            var idxClub = rdr.GetOrdinal("ClubId");
            dirigente.ClubId = rdr.IsDBNull(idxClub) ? 0 : rdr.GetInt32(idxClub);

            return dirigente;
        }
    }
}
