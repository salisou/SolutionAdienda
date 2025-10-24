using Microsoft.EntityFrameworkCore;

namespace Api.Models
{
    [Index("Email", IsUnique = true)]
    public class Clienti
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Cognome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Stato { get; set; } = string.Empty;
        public string Indirizzo { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
