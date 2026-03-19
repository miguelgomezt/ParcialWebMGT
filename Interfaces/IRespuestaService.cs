using ApiConciertos.Models;

namespace ApiConciertos.Interfaces
{
    public interface IRespuestaService
    {
        Task<List<Respuestas>> GetAll();
        Task<List<Respuestas?>> getByClientId(Guid id);

        Task<Respuestas> Create(Respuestas respuestas);

        Task<bool> ValidateTk(Guid id);

        Task<bool> CancelTk(Guid id);
    }
}
