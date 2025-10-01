namespace ClubesAPI.Dtos
{
    public class SocioDto
    {
        public int SocioId { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Dni { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public DateTime FechaAsociado { get; set; }
        public int CantidadAsistencias { get; set; }
        public int ClubId { get; set; }
    }
}
