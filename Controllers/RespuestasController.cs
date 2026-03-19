using ApiConciertos.Interfaces;
using ApiConciertos.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace ApiConciertos.Controllers
{
    public class RespuestasController : Controller
    {
        [ApiController]
        [Route("api/[controller]")]
      
            public IActionResult Index()
            {
                return View();
            }
            private readonly IRespuestaService _respuestaService;

            public RespuestasController(IRespuestaService respuestaService)
            {
                _respuestaService = respuestaService;
            }

            [HttpGet]
            [Authorize(Roles = "Admin")]
            public async Task<IActionResult> GetAll() => Ok(await _respuestaService.GetAll());

            [HttpGet("{id}")]
            public async Task<IActionResult> getByClientId(Guid id)
            {
          
                string UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
          
                var ticket = await _respuestaService.getByPreguntaId(id);

                return ticket != null ? Ok(ticket) : NotFound();
              
            }

            [HttpPost]
            public async Task<IActionResult> Create([FromBody] Respuestas newRespuesta)
            {

                var createdTk = await _respuestaService.Create(newRespuesta);
                return Ok(createdTk);
            }

            [HttpPatch("{id}/enjoy")]
            public async Task<IActionResult> EnjoiTicket(Guid id)
            {

                return await _respuestaService.ValidateTk(id) ? Ok("Enjoi the event") : NotFound();
            }

            [HttpPatch("{id}/cancell")]
            public async Task<IActionResult> CancelTicket(Guid id)
            {
                return await _respuestaService.CancelTk(id) ? Ok("Ticket was cancelled") : NotFound();
            }
        }
    }
}
