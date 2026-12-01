using System;
using EscalaMensal.Domain.Enums;

namespace EscalaMensal.Domain.Entities
{
    public class AuditoriaEscala
    {
        public int Id { get; private set; }
        public int EscalaId { get; private set; }
        public Escala? Escala { get; private set; }
        public int? UsuarioId { get; private set; }
        public string UsuarioNome { get; private set; } = string.Empty;
        public TipoAcaoAuditoriaEnum TipoAcao { get; private set; }
        public string Descricao { get; private set; } = string.Empty;
        public DateTime DataHora { get; private set; }

        private AuditoriaEscala() { }

        public AuditoriaEscala(
            int escalaId,
            int? usuarioId,
            string usuarioNome,
            TipoAcaoAuditoriaEnum tipoAcao,
            string descricao,
            DateTime? dataHora = null)
        {
            EscalaId = escalaId;
            UsuarioId = usuarioId;
            UsuarioNome = string.IsNullOrWhiteSpace(usuarioNome) ? "Sistema" : usuarioNome;
            TipoAcao = tipoAcao;
            Descricao = descricao;
            DataHora = dataHora ?? DateTime.UtcNow;
        }
    }
}
