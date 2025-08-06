using GestorTareaPersonales.DTOs;
using GestorTareaPersonales.Models;

namespace GestorTareaPersonales.DAL
{
    public interface ITareasRepository
    {
        public Task<ICollection<Tareas>> GetAllTareas();
        public Task<Tareas> GetTareaById(int id);
        public Task<MensajeFeedback> CreateTarea(Tareas tarea);
        public Task<MensajeFeedback> DeleteTarea(int id);
        public Task<MensajeFeedback> PutTarea(Tareas tarea);

    }
}
