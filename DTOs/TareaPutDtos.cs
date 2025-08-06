using System.ComponentModel.DataAnnotations;

namespace GestorTareaPersonales.DTOs
{
    public class TareaPutDtos
    {
        [Required(ErrorMessage ="Su id es requerido")]
        public int Id { get; set; }
        [Required(ErrorMessage ="Su titulo es requerido")]
        [StringLength(50,ErrorMessage ="Su titulo debe de tener un maximo de 50 caracteres")]
        public string Titulo { get; set; }
        [StringLength(100, ErrorMessage = "Su titulo debe de tener un maximo de 50 caracteres")]
        public string? Descripcion { get; set; }
    }
}
