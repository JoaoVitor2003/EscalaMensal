using System.Threading.Tasks;
using EscalaMensal.Application.DTOs.Estatisticas;

namespace EscalaMensal.Application.Interfaces
{
    public interface IEstatisticasService
    {
        Task<EstatisticasPastoraisDto> ObterEstatisticasAsync(int ano, int? mes, int? paroquiaId, int? usuarioId = null, int? perfil = null);
    }
}
