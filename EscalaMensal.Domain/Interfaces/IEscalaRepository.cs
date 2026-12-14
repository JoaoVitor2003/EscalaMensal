using EscalaMensal.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscalaMensal.Domain.Interfaces
{
    public interface IEscalaRepository
    {
        Task<Escala?> ObterPorMesAnoAsync(int mes, int ano, int? usuarioId = null, int? perfil = null, int? paroquiaId = null);
        Task<List<Escala>> ObterTodasAsync(int? usuarioId = null, int? perfil = null, int? paroquiaId = null);
        Task<Escala?> ObterPorIdAsync(int id);
        Task<Escala?> ObterPorCodigoPublicoAsync(string codigoPublico);
        Task AdicionarAsync(Escala escala);
        Task AtualizarAsync(Escala escala);
        Task RemoverAsync(int id);
    }

}
