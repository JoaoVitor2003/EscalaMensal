using EscalaMensal.Application.DTOs.Missa;
using EscalaMensal.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscalaMensal.Application.DTOs.Escala
{
    public class EscalaDto
    {
        public int Id { get; set; }
        public DateOnly DataInicio { get; set; }
        public DateOnly DataFim { get; set; }
        public int LimitePermitido { get; set; }
        public int? CriadoPorUsuarioId { get; set; }
        public int? ParoquiaId { get; set; }
        public StatusEscalaEnum Status { get; set; } = StatusEscalaEnum.Rascunho;
        public DateTime? DataPublicacao { get; set; }
        public string? CodigoPublico { get; set; }
        public ICollection<MissasDto> Missas { get; set; } = new List<MissasDto>();
    }
}
