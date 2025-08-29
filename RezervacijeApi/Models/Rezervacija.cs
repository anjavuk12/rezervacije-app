namespace RezervacijeApi.Models
{
    public class Rezervacija
    {
        public int Id { get; set; }
        public string Ime { get; set; } = string.Empty;
        public DateTime Datum { get; set; }
        public string Termin { get; set; } = string.Empty;
    }
}