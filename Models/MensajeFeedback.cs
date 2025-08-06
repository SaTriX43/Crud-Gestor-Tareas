namespace GestorTareaPersonales.Models
{
    public class MensajeFeedback
    {
        public string Mensaje { get; set; }
        public int? Id {get; set;}
        public Tareas? Tarea { get; set; }
    }
}
