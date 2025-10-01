using ClubesAPI.Models;
using ClubesAPI.Data.Interfaces; // Ajusta si usás interfaces en otra carpeta
using Microsoft.Data.SqlClient;
using System.Data;

namespace ClubesAPI.Data
{
    public class ClubRepository : IClubRepository
    {
        private readonly string _connectionString;
        public ClubRepository(IConfiguration config) => _connectionString = config.GetConnectionString("DefaultConnection");

        // GET: todos los clubes
        public async Task<List<Club>> GetAllAsync()
        {
            var list = new List<Club>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"SELECT ClubId, Nombre, CantidadSocios,
                                                CantidadTitulos, FechaFundacion, UbicacionEstadio, NombreEstadio
                                             FROM dbo.Club", conn);
            await conn.OpenAsync();
            using var rdr = await cmd.ExecuteReaderAsync();
            while (await rdr.ReadAsync())
            {
                list.Add(MapToClub(rdr));
            }

            return list;
        }

        // GET: un club por id
        public async Task<Club?> GetByIdAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"SELECT ClubId, Nombre, CantidadSocios, CantidadTitulos,
                                                    FechaFundacion, UbicacionEstadio, NombreEstadio
                                             FROM dbo.Club
                                             WHERE ClubId = @Id", conn);

            cmd.Parameters.AddWithValue("@Id", id);

            await conn.OpenAsync();
            using var rdr = await cmd.ExecuteReaderAsync();

            if (await rdr.ReadAsync())
                return MapToClub(rdr);

            return null;
        }

        // POST: crear nuevo club
        public async Task<int> CreateAsync(Club club)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"
                INSERT INTO dbo.Club (Nombre, CantidadSocios, CantidadTitulos, FechaFundacion, UbicacionEstadio, NombreEstadio)
                VALUES (@Nombre, @CantSocios, @CantTitulos, @FechaFundacion, @UbicEstadio, @NomEstadio);
                SELECT CAST(SCOPE_IDENTITY() AS INT);", conn);

            cmd.Parameters.AddWithValue("@Nombre", club.Nombre);
            cmd.Parameters.AddWithValue("@CantSocios", club.CantidadSocios);
            cmd.Parameters.AddWithValue("@CantTitulos", club.CantidadTitulos);
            cmd.Parameters.AddWithValue("@FechaFundacion", club.FechaFundacion);
            cmd.Parameters.AddWithValue("@UbicEstadio", (object?)club.UbicacionEstadio ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NomEstadio", (object?)club.NombreEstadio ?? DBNull.Value);

            await conn.OpenAsync();
            var newId = (int)await cmd.ExecuteScalarAsync();

            return newId;
        }

        // PUT: actualizar club existente
        public async Task<bool> UpdateAsync(int id, Club club)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"
                UPDATE dbo.Club
                SET Nombre = @Nombre,
                    CantidadSocios = @CantSocios,
                    CantidadTitulos = @CantTitulos,
                    FechaFundacion = @FechaFundacion,
                    UbicacionEstadio = @UbicEstadio,
                    NombreEstadio = @NomEstadio
                WHERE ClubId = @Id", conn);

            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Nombre", club.Nombre);
            cmd.Parameters.AddWithValue("@CantSocios", club.CantidadSocios);
            cmd.Parameters.AddWithValue("@CantTitulos", club.CantidadTitulos);
            cmd.Parameters.AddWithValue("@FechaFundacion", club.FechaFundacion);
            cmd.Parameters.AddWithValue("@UbicEstadio", (object?)club.UbicacionEstadio ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NomEstadio", (object?)club.NombreEstadio ?? DBNull.Value);

            await conn.OpenAsync();
            var rows = await cmd.ExecuteNonQueryAsync();

            return rows > 0;
        }

        // DELETE: eliminar club (opcional, si lo necesitás)
        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DELETE FROM dbo.Club WHERE ClubId = @Id", conn);

            cmd.Parameters.AddWithValue("@Id", id);

            await conn.OpenAsync();
            var rows = await cmd.ExecuteNonQueryAsync();

            return rows > 0;
        }

        // --- Helper privado para mapear un SqlDataReader a Club ---
        private Club MapToClub(SqlDataReader rdr)
        {
            var club = new Club();
            var idxId = rdr.GetOrdinal("ClubId");
            club.ClubId = rdr.IsDBNull(idxId) ? 0 : rdr.GetInt32(idxId);

            var idxNombre = rdr.GetOrdinal("Nombre");
            club.Nombre = rdr.IsDBNull(idxNombre) ? string.Empty : rdr.GetValue(idxNombre)?.ToString() ?? string.Empty;

            var idxSocios = rdr.GetOrdinal("CantidadSocios");
            club.CantidadSocios = rdr.IsDBNull(idxSocios) ? 0 : rdr.GetInt32(idxSocios);

            var idxTitulos = rdr.GetOrdinal("CantidadTitulos");
            club.CantidadTitulos = rdr.IsDBNull(idxTitulos) ? 0 : rdr.GetInt32(idxTitulos);

            var idxFecha = rdr.GetOrdinal("FechaFundacion");
            club.FechaFundacion = rdr.IsDBNull(idxFecha) ? DateTime.MinValue : rdr.GetDateTime(idxFecha);

            var idxUbic = rdr.GetOrdinal("UbicacionEstadio");
            club.UbicacionEstadio = rdr.IsDBNull(idxUbic) ? string.Empty : rdr.GetValue(idxUbic)?.ToString() ?? string.Empty;

            var idxEstadio = rdr.GetOrdinal("NombreEstadio");
            club.NombreEstadio = rdr.IsDBNull(idxEstadio) ? string.Empty : rdr.GetValue(idxEstadio)?.ToString() ?? string.Empty;

            return club;
        }
    }
}
