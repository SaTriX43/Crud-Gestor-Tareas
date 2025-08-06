using GestorTareaPersonales.DTOs;
using GestorTareaPersonales.Models;
using GestorTareaPersonales.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GestorTareaPersonales.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TareasController : ControllerBase
    {
        private readonly ITareasServices _tareaService;

        public TareasController(ITareasServices tareaService)
        {
            _tareaService = tareaService;
        }

        public async Task<IActionResult> GetAllTareas()
        {
            var tareas = await _tareaService.GetAllTareas();

            if (tareas == null ) {
                return NotFound("No se ha encontrado tareas");
            }

            if (tareas.Count() == 0) {
                return BadRequest("No hay tareas disponibles");
            }

            return Ok(tareas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTareaById(int id)
        {
            if(id <= 0)
            {
                return BadRequest("Su id no puede ser menor o igual a 0");
            }

            var tarea = await _tareaService.GetTareaById(id);

            if (tarea == null) {
                return NotFound($"Su tarea con id = {id} no fue encontrada");
            }

            return Ok(tarea);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTarea([FromBody]TareasDtos tarea)
        {
            if (tarea == null)
            {
                return BadRequest("Su tarea no puede ser nula");
            }

            if (!ModelState.IsValid) {
                return BadRequest(ModelState);
            }

            var mensaje = await _tareaService.CreateTarea(tarea);

            if (mensaje == null) {
                return BadRequest("Su tarea no pudo ser creada");
            }

            return Ok(mensaje);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTarea(int id)
        {
            if(id <= 0)
            {
                return BadRequest("Su id no puede ser igual o menor a 0");
            }

            var mensaje = await _tareaService.DeleteTarea(id);

            if (mensaje == null)
            {
                return NotFound($"Su tarea con id = {id} no ah sido encontrada");
            }

            return Ok(mensaje);    
        }

        [HttpPut]
        public async Task<IActionResult> PutTarea([FromBody] TareaPutDtos tarea)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (tarea.Id <= 0)
            {
                return BadRequest("Su id no puede ser menor o igual a 0");
            }


            var mensaje = await _tareaService.PutTarea(tarea);

            if (mensaje == null)
            {
                return NotFound($"Su tarea con id = {tarea.Id} no fue encontrada");
            }

            return Ok(mensaje);
        }
    }
}
