using GestorTareaPersonales.DAL;
using GestorTareaPersonales.DTOs;
using GestorTareaPersonales.Models;

namespace GestorTareaPersonales.Services
{
    public class TareasServices : ITareasServices
    {
        private readonly ITareasRepository _tareasRepository;

        public TareasServices(ITareasRepository tareasRepository) {
            _tareasRepository = tareasRepository;
        }


        public async Task<ICollection<Tareas>> GetAllTareas()
        {
            var tareas = await _tareasRepository.GetAllTareas();
            return tareas;
        }

        public async Task<Tareas> GetTareaById(int id)
        {
            var tarea = await _tareasRepository.GetTareaById(id);
            return tarea;
        }

        public async Task<MensajeFeedback> CreateTarea(TareasDtos tarea)
        {
            var tareaModel = new Tareas
            {
                Titulo = tarea.Titulo,
            };

            if(!string.IsNullOrWhiteSpace(tarea.Descripcion))
            {
                tareaModel.Descripcion = tarea.Descripcion;
            }
            var mensaje = await _tareasRepository.CreateTarea(tareaModel);

            return mensaje;
        }

        public async Task<MensajeFeedback> DeleteTarea(int id)
        {
            var mensaje = await _tareasRepository.DeleteTarea(id);
            return mensaje;
        }

        public async Task<MensajeFeedback> PutTarea(TareaPutDtos tarea)
        {
            var tareaModel = new Tareas
            {
                Id = tarea.Id,
                Titulo = tarea.Titulo,
                Descripcion = tarea.Descripcion
            };

            var mensaje = await _tareasRepository.PutTarea(tareaModel);
            return mensaje;
        }
    }
}
