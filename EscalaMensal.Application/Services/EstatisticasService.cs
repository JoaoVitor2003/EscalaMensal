using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EscalaMensal.Application.DTOs.Estatisticas;
using EscalaMensal.Application.Interfaces;
using EscalaMensal.Domain.Interfaces;

namespace EscalaMensal.Application.Services
{
    public class EstatisticasService : IEstatisticasService
    {
        private readonly IEscalaRepository _escalaRepository;
        private readonly IMembroRepository _membroRepository;

        public EstatisticasService(
            IEscalaRepository escalaRepository,
            IMembroRepository membroRepository)
        {
            _escalaRepository = escalaRepository;
            _membroRepository = membroRepository;
        }

        public async Task<EstatisticasPastoraisDto> ObterEstatisticasAsync(
            int ano,
            int? mes,
            int? paroquiaId,
            int? usuarioId = null,
            int? perfil = null)
        {
            var escalas = await _escalaRepository.ObterTodasAsync(usuarioId, perfil, paroquiaId);
            var todosMembros = await _membroRepository.ObterTodosAsync(paroquiaId);
            var membrosAtivos = todosMembros.Where(m => m.Ativo).OrderBy(m => m.Nome).ToList();

            var missasPeriodo = escalas
                .SelectMany(e => e.Missas)
                .Where(m => m.Dia.Year == ano && (!mes.HasValue || m.Dia.Month == mes.Value))
                .ToList();

            var todosItens = missasPeriodo
                .SelectMany(m => m.ItensMissa.Select(item => new { Missa = m, Item = item }))
                .ToList();

            int totalVagas = todosItens.Count;
            int vagasPreenchidas = todosItens.Count(x => x.Item.MembroId.HasValue);
            int vagasAbertas = totalVagas - vagasPreenchidas;
            double taxaPreenchimento = totalVagas > 0 ? Math.Round((double)vagasPreenchidas / totalVagas * 100.0, 1) : 0;

            // Mapa de estatísticas por membro (inicia com todos os membros ativos)
            var mapaMembros = membrosAtivos.ToDictionary(
                m => m.Id,
                m => new MembroEstatisticaDto
                {
                    MembroId = m.Id,
                    Nome = m.Nome,
                    Cargo = m.Cargo,
                    Nivel = m.Nivel,
                    Ativo = m.Ativo
                });

            var diasPorMembro = new Dictionary<int, HashSet<DateOnly>>();
            var funcoesPorMembro = new Dictionary<int, Dictionary<int, FuncaoContagemDto>>();

            foreach (var entry in todosItens)
            {
                if (!entry.Item.MembroId.HasValue) continue;
                int mId = entry.Item.MembroId.Value;

                if (!mapaMembros.TryGetValue(mId, out var stat))
                {
                    // Membro eventualmente inativado após ter sido escalado no período
                    var mEntity = entry.Item.Membro;
                    stat = new MembroEstatisticaDto
                    {
                        MembroId = mId,
                        Nome = mEntity?.Nome ?? $"Membro #{mId}",
                        Cargo = mEntity?.Cargo ?? Domain.Enums.CargoEnum.Coroinha,
                        Nivel = mEntity?.Nivel ?? Domain.Enums.NivelEnum.Nivel1,
                        Ativo = mEntity?.Ativo ?? false
                    };
                    mapaMembros[mId] = stat;
                }

                stat.TotalParticipacoes++;

                if (!diasPorMembro.TryGetValue(mId, out var diasSet))
                {
                    diasSet = new HashSet<DateOnly>();
                    diasPorMembro[mId] = diasSet;
                }
                diasSet.Add(entry.Missa.Dia);

                if (entry.Item.Funcao != null)
                {
                    if (!funcoesPorMembro.TryGetValue(mId, out var fDict))
                    {
                        fDict = new Dictionary<int, FuncaoContagemDto>();
                        funcoesPorMembro[mId] = fDict;
                    }

                    if (!fDict.TryGetValue(entry.Item.FuncaoId, out var fCount))
                    {
                        fCount = new FuncaoContagemDto
                        {
                            FuncaoId = entry.Item.FuncaoId,
                            Nome = entry.Item.Funcao.Nome,
                            Abreviacao = !string.IsNullOrWhiteSpace(entry.Item.Funcao.Abreviacao)
                                ? entry.Item.Funcao.Abreviacao
                                : entry.Item.Funcao.Nome,
                            Quantidade = 0
                        };
                        fDict[entry.Item.FuncaoId] = fCount;
                    }
                    fCount.Quantidade++;
                }
            }

            foreach (var kv in mapaMembros)
            {
                if (diasPorMembro.TryGetValue(kv.Key, out var dSet))
                    kv.Value.DiasDistintos = dSet.Count;

                if (funcoesPorMembro.TryGetValue(kv.Key, out var fDict))
                {
                    kv.Value.FuncoesExercidas = fDict.Values
                        .OrderByDescending(f => f.Quantidade)
                        .ThenBy(f => f.Abreviacao)
                        .ToList();
                }
            }

            var ranking = mapaMembros.Values
                .OrderByDescending(m => m.TotalParticipacoes)
                .ThenBy(m => m.Nome)
                .ToList();

            var semEscala = ranking
                .Where(m => m.Ativo && m.TotalParticipacoes == 0)
                .OrderBy(m => m.Nome)
                .ToList();

            var ativosStats = ranking.Where(m => m.Ativo).ToList();
            int ativosEscalados = ativosStats.Count(m => m.TotalParticipacoes > 0);
            double media = ativosStats.Any()
                ? Math.Round(ativosStats.Average(m => m.TotalParticipacoes), 1)
                : 0;

            // Índice de Equilíbrio (0 a 100%): baseado no coeficiente de variação (quanto menor a dispersão, maior o equilíbrio)
            double indiceEquilibrio = 100;
            if (ativosStats.Count > 1 && media > 0)
            {
                double variancia = ativosStats.Average(m => Math.Pow(m.TotalParticipacoes - media, 2));
                double desvioPadrao = Math.Sqrt(variancia);
                double cv = desvioPadrao / media;
                indiceEquilibrio = Math.Round(Math.Clamp((1.0 - Math.Min(cv, 1.0)) * 100.0, 0, 100), 1);
            }
            else if (ativosStats.Count > 0 && media == 0)
            {
                indiceEquilibrio = 0;
            }

            var distribuicaoFuncoes = todosItens
                .Where(x => x.Item.Funcao != null)
                .GroupBy(x => x.Item.FuncaoId)
                .Select(g =>
                {
                    var func = g.First().Item.Funcao!;
                    int total = g.Count();
                    int preenchidas = g.Count(x => x.Item.MembroId.HasValue);
                    return new FuncaoEstatisticaDto
                    {
                        FuncaoId = func.Id,
                        Nome = func.Nome,
                        Abreviacao = !string.IsNullOrWhiteSpace(func.Abreviacao) ? func.Abreviacao : func.Nome,
                        TotalVagas = total,
                        VagasPreenchidas = preenchidas,
                        VagasAbertas = total - preenchidas
                    };
                })
                .OrderByDescending(f => f.TotalVagas)
                .ThenBy(f => f.Nome)
                .ToList();

            return new EstatisticasPastoraisDto
            {
                Ano = ano,
                Mes = mes,
                TotalMissas = missasPeriodo.Count,
                TotalVagas = totalVagas,
                VagasPreenchidas = vagasPreenchidas,
                VagasAbertas = vagasAbertas,
                TaxaPreenchimentoPercent = taxaPreenchimento,
                TotalMembrosAtivos = membrosAtivos.Count,
                MembrosEscaladosCount = ativosEscalados,
                MembrosSemEscalaCount = semEscala.Count,
                MediaParticipacoesPorMembro = media,
                IndiceEquilibrioPercent = indiceEquilibrio,
                RankingMembros = ranking,
                MembrosSemEscala = semEscala,
                DistribuicaoFuncoes = distribuicaoFuncoes
            };
        }
    }
}
