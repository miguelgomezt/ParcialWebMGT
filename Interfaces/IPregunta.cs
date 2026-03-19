using ApiConciertos.Models;
using System.Diagnostics;

namespace ApiConciertos.Interfaces
{
    public interface IPregunta
        {
            Task<List<Pregunta>> GetAll();
            Task<Pregunta?> getById(Guid id);

            Task<Pregunta> Create(Pregunta pregunta);

            Task<bool> Update(Guid id, Pregunta pregunta);

            Task<bool> ChangeStatus(Guid id);
        }
    }