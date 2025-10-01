namespace ClubesAPI.Dtos
{
    public class CreateDirigenteDto
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Dni { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public int ClubId { get; set; }
    }
}
