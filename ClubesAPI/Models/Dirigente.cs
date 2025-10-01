namespace ClubesAPI.Models
{
    public class Dirigente
    {
        public int DirigenteId { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Dni { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public int ClubId { get; set; } // FK hacia Club
    }
}
