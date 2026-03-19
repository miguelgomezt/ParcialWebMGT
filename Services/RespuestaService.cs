using ApiConciertos.DAO;
using ApiConciertos.Interfaces;
using ApiConciertos.Models;

namespace ApiConciertos.Services
{
    public class RespuestaService : IRespuestaService
    {
        private readonly ApplicationDbContext _context;

        public RespuestaService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Respuestas>> GetAll()
        {
            return await _context.Tickets.Include(t => t.Evento).Include(t => t.Cliente).ToListAsync();
        }
        public async Task<List<Respuestas?>> getByClientId(Guid client_id, string identifier)
        {
  
            if (!await validateIdentity(RespuestasId)) return null;

            return await _context.Tickets.Include(t => t.Evento).Where(c => c.ClienteId == client_id).ToListAsync();
        }

        public async Task<Respuestas?> Create(Respuestas respuestas)
        {
            int respuestasExist = _context.Events.Where(e => e.RespuestasId == respuestas.RespuestasId).Count();
            if (respuestasExist == 0) throw new Exception("Event not found");

            _context.Tickets.Add(respuestas);
            await _context.SaveChangesAsync();
            return respuestas;
        }

        public async Task<bool> ValidateTk(Guid id)
        {
            var respuestasExist = await _context.Tickets.FindAsync(id);
            if (respuestasExist == null) return false;

            respuestasExist.respuestasExist = "Enjoyed";
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CancelTk(Guid id)
        {
            var respuestasExist = await _context.Tickets.FindAsync(id);
            if (respuestasExist == null) return false;

            respuestasExist.respuestaStatus = "Cancelled";
            await _context.SaveChangesAsync();
            return true;
        }
        private async Task<bool> validateIdentity(Guid pregunta)
        {
            var preguntaExist = await _context.Pregunta.FindAsync(pregunta);
            return pregunta == preguntaExist?.IdentityUserId;
        }
    }
}
