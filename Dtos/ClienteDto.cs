using System.ComponentModel.DataAnnotations;

namespace Dtos
{
    public class ClienteDto
    {
        [Required(ErrorMessage = "Il campo 'Nome' é obbligatorio")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Il campo 'Cognome' é obbligatorio")]
        public string Cognome { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Phone]
        public string? Telefono { get; set; } = string.Empty;
        public string? Stato { get; set; } = string.Empty;
        public string Indirizzo { get; set; } = string.Empty;
    }
}
