using System;
using EscalaMensal.Domain.Enums;

namespace EscalaMensal.Application.DTOs.Auditoria
{
    public class AuditoriaEscalaDto
    {
        public int Id { get; set; }
        public int EscalaId { get; set; }
        public int? UsuarioId { get; set; }
        public string UsuarioNome { get; set; } = string.Empty;
        public TipoAcaoAuditoriaEnum TipoAcao { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public DateTime DataHora { get; set; }
    }
}
