using GestorTareaPersonales.DTOs;
using GestorTareaPersonales.Models;

namespace GestorTareaPersonales.Services
{
    public interface ITareasServices
    {
        public Task<ICollection<Tareas>> GetAllTareas();
        public Task<Tareas> GetTareaById(int id);
        public Task<MensajeFeedback> CreateTarea(TareasDtos tarea);
        public Task<MensajeFeedback> DeleteTarea(int id);
        public Task<MensajeFeedback> PutTarea(TareaPutDtos tarea);
    }
}
