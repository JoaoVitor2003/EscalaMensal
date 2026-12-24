using System;
using System.Collections.Generic;

namespace EscalaMensal.Application.DTOs.Escala
{
    public class RaioXEscalaDto
    {
        public int EscalaId { get; set; }
        public int TotalAlertas { get; set; }
        public int TotalCriticos { get; set; }
        public int TotalAvisos { get; set; }
        public bool ProntaParaPublicar => TotalCriticos == 0 && TotalAvisos == 0;
        public List<RaioXAlertaDto> VagasEmAberto { get; set; } = new();
        public List<RaioXAlertaDto> IrmaosSeparados { get; set; } = new();
        public List<RaioXAlertaDto> ConflitosRestricao { get; set; } = new();
        public List<RaioXAlertaDto> SobrecargaMesmoDia { get; set; } = new();
        public List<RaioXAlertaDto> AcimaDoLimite { get; set; } = new();
        public List<string> MembrosAtivosSemEscala { get; set; } = new();
    }

    public class RaioXAlertaDto
    {
        public string Titulo { get; set; } = string.Empty;
        public string Detalhe { get; set; } = string.Empty;
        public DateOnly? Dia { get; set; }
        public TimeOnly? Horario { get; set; }
        public string Severidade { get; set; } = "Aviso"; // "Critico" | "Aviso"
    }
}
