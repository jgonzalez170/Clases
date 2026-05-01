using System.ComponentModel.DataAnnotations;

namespace Clases.Data
{
    public class Persona
    {
        [Required(ErrorMessage ="El nombre es obligatorio.")]
        public string? Nombre { get; set; }
        [Required(ErrorMessage ="La calificación es obligatoria.")]
        [Range(0, 10, ErrorMessage ="La calificación debe estar entre 0 y 10.")]
        public string? Calificacion { get; set; }
        [Required(ErrorMessage ="El correo es obligatorio.")]
        [EmailAddress(ErrorMessage ="El correo no es válido.")]
        public string? Correo { get; set; }
    }
}
