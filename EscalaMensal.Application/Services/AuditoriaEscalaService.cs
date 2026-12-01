using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EscalaMensal.Application.DTOs.Auditoria;
using EscalaMensal.Application.Interfaces;
using EscalaMensal.Domain.Entities;
using EscalaMensal.Domain.Enums;
using EscalaMensal.Domain.Interfaces;

namespace EscalaMensal.Application.Services
{
    public class AuditoriaEscalaService : IAuditoriaEscalaService
    {
        private readonly IAuditoriaEscalaRepository _auditoriaRepository;
        private readonly IUsuarioAtualService _usuarioAtualService;

        public AuditoriaEscalaService(
            IAuditoriaEscalaRepository auditoriaRepository,
            IUsuarioAtualService usuarioAtualService)
        {
            _auditoriaRepository = auditoriaRepository;
            _usuarioAtualService = usuarioAtualService;
        }

        public async Task RegistrarAsync(int escalaId, TipoAcaoAuditoriaEnum tipoAcao, string descricao)
        {
            var usuarioId = _usuarioAtualService.ObterUsuarioId();
            var usuarioNome = _usuarioAtualService.ObterUsuarioNome();

            var registro = new AuditoriaEscala(
                escalaId: escalaId,
                usuarioId: usuarioId,
                usuarioNome: usuarioNome,
                tipoAcao: tipoAcao,
                descricao: descricao,
                dataHora: DateTime.UtcNow);

            await _auditoriaRepository.AdicionarAsync(registro);
        }

        public async Task<List<AuditoriaEscalaDto>> ObterPorEscalaIdAsync(int escalaId, int limite = 200)
        {
            var logs = await _auditoriaRepository.ObterPorEscalaIdAsync(escalaId, limite);

            return logs.Select(l => new AuditoriaEscalaDto
            {
                Id = l.Id,
                EscalaId = l.EscalaId,
                UsuarioId = l.UsuarioId,
                UsuarioNome = l.UsuarioNome,
                TipoAcao = l.TipoAcao,
                Descricao = l.Descricao,
                DataHora = DateTime.SpecifyKind(l.DataHora, DateTimeKind.Utc)
            }).ToList();
        }
    }
}
