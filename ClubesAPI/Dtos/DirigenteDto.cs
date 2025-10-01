namespace ClubesAPI.Dtos
{
    public class DirigenteDto
    {
        public int DirigenteId { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Dni { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public int ClubId { get; set; }
    }
}
