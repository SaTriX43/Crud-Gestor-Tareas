using GestorTareaPersonales.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Threading;

namespace GestorTareaPersonales.DAL
{
    public class TareasRepository : ITareasRepository
    {
        private readonly ApplicationDbContext _context;
        public TareasRepository(ApplicationDbContext context) { _context = context; }

        public async Task<ICollection<Tareas>> GetAllTareas()
        {
            try
            {
                var tareas = await _context.Tareas.ToListAsync();
                return tareas;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"Error en la base de datos al obtener tareas",ex);
                throw;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error en el servidor al obtener tareas", ex);
                throw;
            }
        }
        public async Task<Tareas> GetTareaById(int id)
        {
            try
            {
                var tarea = await _context.Tareas.FindAsync(id);
                return tarea;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"Error en la base de datos al obtener tarea por id", ex);
                throw;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error en el servidor al obtener tarea por id", ex);
                throw;
            }
        }
        public async Task<MensajeFeedback> CreateTarea(Tareas tarea)
        {
            
            try
            {
                _context.Tareas.Add(tarea);   
                await _context.SaveChangesAsync();
                return new MensajeFeedback
                {
                    Mensaje = "Su tarea a sido creada con exito",
                };
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"Error en la base de datos al crear tarea", ex);
                throw;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error en el servidor al crear tarea", ex);
                throw;
            }
            
        }
        public async Task<MensajeFeedback> DeleteTarea(int id)
        {
            try
            {
                var tareaEncontrada = await _context.Tareas.FindAsync(id);

                if(tareaEncontrada == null)
                {
                    return null;
                }

                _context.Remove(tareaEncontrada);
                await _context.SaveChangesAsync();

                return new MensajeFeedback
                {
                    Mensaje = "Su tarea a sido eliminada correctamente",
                    Id = id
                };
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"Error en la base de datos al eliminar tarea", ex);
                throw;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error en el servidor al eliminar tarea", ex);
                throw;
            }
        }
        public async Task<MensajeFeedback> PutTarea(Tareas tarea)
        {
            try
            {
                var tareaEncontrada = await _context.Tareas.FindAsync(tarea.Id);

                if (tareaEncontrada == null)
                {
                    return null;
                }

                if(!string.IsNullOrWhiteSpace(tarea.Descripcion))
                {
                    tareaEncontrada.Descripcion = tarea.Descripcion;
                }

                tareaEncontrada.Titulo = tarea.Titulo;
                await _context.SaveChangesAsync();
                return new MensajeFeedback
                {
                    Mensaje = "Su tarea a sido actualizada con exito",
                    Id=tarea.Id,
                };
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"Error en la base de datos al actualizar tarea", ex);
                throw;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error en el servidor al actualizar tarea", ex);
                throw;
            }
        }
    }
}
