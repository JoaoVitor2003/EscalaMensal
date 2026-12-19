using System;
using System.Collections.Generic;
using EscalaMensal.Domain.Enums;

namespace EscalaMensal.Application.DTOs.Escala
{
    public class EscalaPublicaDto
    {
        public string CodigoPublico { get; set; } = string.Empty;
        public string ParoquiaNome { get; set; } = string.Empty;
        public DateOnly DataInicio { get; set; }
        public DateOnly DataFim { get; set; }
        public StatusEscalaEnum Status { get; set; }
        public List<MembroPublicoDto> Membros { get; set; } = new();
        public List<CompromissoPublicoDto> Compromissos { get; set; } = new();
    }

    public class MembroPublicoDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public CargoEnum Cargo { get; set; }
    }

    public class CompromissoPublicoDto
    {
        public int MissaId { get; set; }
        public DateOnly Dia { get; set; }
        public TimeOnly Horario { get; set; }
        public int MembroId { get; set; }
        public string FuncaoNome { get; set; } = string.Empty;
        public string FuncaoAbreviacao { get; set; } = string.Empty;
    }
}
