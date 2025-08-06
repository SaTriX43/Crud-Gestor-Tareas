using System.ComponentModel.DataAnnotations;

namespace GestorTareaPersonales.DTOs
{
    public class TareasDtos
    {
        [Required(ErrorMessage ="El titulo es requerido")]
        [StringLength(50,ErrorMessage ="Su titulo como maximo debe de tener 50 caracteres")]
        public string Titulo { get; set; }
        [StringLength(100, ErrorMessage = "Su Descripcion como maximo debe de tener 100 caracteres")]
        public string? Descripcion { get; set; }
    }
}
