using System.Collections.Generic;
using EscalaMensal.Domain.Enums;

namespace EscalaMensal.Application.DTOs.Estatisticas
{
    public class EstatisticasPastoraisDto
    {
        public int Ano { get; set; }
        public int? Mes { get; set; }
        public int TotalMissas { get; set; }
        public int TotalVagas { get; set; }
        public int VagasPreenchidas { get; set; }
        public int VagasAbertas { get; set; }
        public double TaxaPreenchimentoPercent { get; set; }
        public int TotalMembrosAtivos { get; set; }
        public int MembrosEscaladosCount { get; set; }
        public int MembrosSemEscalaCount { get; set; }
        public double MediaParticipacoesPorMembro { get; set; }
        public double IndiceEquilibrioPercent { get; set; }
        public List<MembroEstatisticaDto> RankingMembros { get; set; } = new();
        public List<MembroEstatisticaDto> MembrosSemEscala { get; set; } = new();
        public List<FuncaoEstatisticaDto> DistribuicaoFuncoes { get; set; } = new();
    }

    public class MembroEstatisticaDto
    {
        public int MembroId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public CargoEnum Cargo { get; set; }
        public NivelEnum Nivel { get; set; }
        public bool Ativo { get; set; }
        public int TotalParticipacoes { get; set; }
        public int DiasDistintos { get; set; }
        public List<FuncaoContagemDto> FuncoesExercidas { get; set; } = new();
    }

    public class FuncaoContagemDto
    {
        public int FuncaoId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Abreviacao { get; set; } = string.Empty;
        public int Quantidade { get; set; }
    }

    public class FuncaoEstatisticaDto
    {
        public int FuncaoId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Abreviacao { get; set; } = string.Empty;
        public int TotalVagas { get; set; }
        public int VagasPreenchidas { get; set; }
        public int VagasAbertas { get; set; }
    }
}
