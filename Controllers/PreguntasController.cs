using ApiConciertos.Interfaces;
using ApiConciertos.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiConciertos.Controllers
{
    public class PreguntasController : Controller
    {

        [ApiController]
        [Route("api/[controller]")]
        [Authorize]
        public class EventosController : Controller
        {
            private readonly IPregunta _preguntaService;

            public EventosController(IPregunta preguntaService)
            {
                _preguntaService = preguntaService;
            }
            public IActionResult Index()
            {
                return View();
            }

            [HttpGet]
            [AllowAnonymous]
            public async Task<IActionResult> GetAll() => Ok(await _preguntaService.GetAll());

            [HttpGet("{id}")]
            public async Task<IActionResult> getById(Guid id)
            {
                var evento = await _preguntaService.getById(id);

                return evento != null ? Ok(evento) : NotFound();

            }

            [HttpPost]
            public async Task<IActionResult> Create([FromBody] Pregunta newPregunta)
            {

                var createdEvent = await _preguntaService.Create(newPregunta);
                return CreatedAtAction(nameof(getById), new { id = createdPregunta.id_evento }, createdPregunta);
            }

            [HttpPut]
            public async Task<IActionResult> Edit(Guid id, [FromBody] Pregunta editedPregunta)
            {

                return await _preguntaService.Update(id, editedPregunta) ? NoContent() : NotFound();
            }

            [HttpPatch("{id}/change-status")]
            public async Task<IActionResult> ChangeStatus(Guid id)
            {
                return await _preguntaService.ChangeStatus(id) ? Ok("Se ha cambiado el estado del evento") : NotFound();
            }




        }
    }
}
