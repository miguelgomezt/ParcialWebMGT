using ApiConciertos.DAO;
using ApiConciertos.Interfaces;
using ApiConciertos.Models;
using System.Diagnostics;

namespace ApiConciertos.Services
{
    public class PreguntaService : IPregunta
    {
        private readonly ApplicationDbContext _context;

        public PreguntaService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Pregunta>> GetAll()
        {
            return await _context.Events.Where(e => e.isActive == 1).ToListAsync();
        }

        public async Task<Pregunta> getById(Guid id) => await _context.Events.FindAsync(id);


        public async Task<Pregunta> Create(Pregunta newPregunta)
        {
            //Agregamos el registro a la lista
            _context.Pregunta.Add(newPregunta);
            await _context.SaveChangesAsync();
            return newPregunta;
        }

        public async Task<bool> Update(Guid id, Pregunta editedPregunta)
        {
            //validar la existencia de un ente supremo
            var preguntaExiste = await getById(id);
            if (preguntaExiste == null) return false;

            preguntaExiste.PreguntaId = editedPregunta.PreguntaId;
            preguntaExiste.Enunciado = editedPregunta.Enunciado;
            preguntaExiste.Categoria = editedPregunta.Categoria;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ChangeStatus(Guid id)
        {
            // Verificamos si existe o no el registro
            var existe = await getById(id);
            if (existe == null) return false;

            existe.isActive = existe.isActive == 1 ? 0 : 1;

            await _context.SaveChangesAsync();

            return true;
        }


    }
}