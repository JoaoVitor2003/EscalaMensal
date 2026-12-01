using System.Collections.Generic;
using System.Threading.Tasks;
using EscalaMensal.Domain.Entities;

namespace EscalaMensal.Domain.Interfaces
{
    public interface IAuditoriaEscalaRepository
    {
        Task AdicionarAsync(AuditoriaEscala auditoria);
        Task<List<AuditoriaEscala>> ObterPorEscalaIdAsync(int escalaId, int limite = 200);
    }
}
