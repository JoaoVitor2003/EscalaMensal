using System.Collections.Generic;
using System.Threading.Tasks;
using EscalaMensal.Application.DTOs.Auditoria;
using EscalaMensal.Domain.Enums;

namespace EscalaMensal.Application.Interfaces
{
    public interface IAuditoriaEscalaService
    {
        Task RegistrarAsync(int escalaId, TipoAcaoAuditoriaEnum tipoAcao, string descricao);
        Task<List<AuditoriaEscalaDto>> ObterPorEscalaIdAsync(int escalaId, int limite = 200);
    }
}
