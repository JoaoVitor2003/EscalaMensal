using System.Linq;
using AutoMapper;
using EscalaMensal.Application.DTOs.ItemMissa;
using EscalaMensal.Application.Interfaces;
using EscalaMensal.Domain.Entities;
using EscalaMensal.Domain.Enums;
using EscalaMensal.Domain.Exceptions;
using EscalaMensal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EscalaMensal.Application.Services
{
    public class ItemMissaService : IItemMissaService
    {
        private readonly IItemMissaRepository _itemMissaRepository;
        private readonly IFuncaoRepository _funcaoRepository;
        private readonly IMembroRepository _membroRepository;
        private readonly IEscalaRepository _escalaRepository;
        private readonly IMissasRepository _missaRepository;
        private readonly IRestricaoRepository _restricaoRepository;
        private readonly ICargoNivelFuncaoPermitidaRepository _cargoNivelFuncaoPermitidaRepository;
        private readonly IMapper _mapper;
        private readonly IAuditoriaEscalaService _auditoriaService;

        public ItemMissaService(
            IItemMissaRepository itemMissaRepository,
            IFuncaoRepository funcaoRepository,
            IMembroRepository membroRepository,
            IEscalaRepository escalaRepository,
            IMissasRepository missaRepository,
            IRestricaoRepository restricaoRepository,
            ICargoNivelFuncaoPermitidaRepository cargoNivelFuncaoPermitidaRepository,
            IMapper mapper,
            IAuditoriaEscalaService auditoriaService)
        {
            _itemMissaRepository = itemMissaRepository;
            _funcaoRepository = funcaoRepository;
            _membroRepository = membroRepository;
            _escalaRepository = escalaRepository;
            _missaRepository = missaRepository;
            _restricaoRepository = restricaoRepository;
            _cargoNivelFuncaoPermitidaRepository = cargoNivelFuncaoPermitidaRepository;
            _mapper = mapper;
            _auditoriaService = auditoriaService;
        }

        public async Task<ItemMissaDto> ObterPorMissaIdAsync(int escalaId)
        {
            var itens = await _itemMissaRepository.ObterPorMissaIdAsync(escalaId);
            var dto = _mapper.Map<ItemMissaDto>(itens);

            return dto;
        }

        private async Task ValidarEscalaNaoPublicadaPorMissaIdAsync(int missaId)
        {
            var missa = await _missaRepository.ObterPorMissaIdAsync(missaId);
            if (missa == null)
            {
                throw new DomainException("Celebração/missa não encontrada.");
            }

            var escala = await _escalaRepository.ObterPorIdAsync(missa.EscalaId);
            if (escala == null)
            {
                throw new DomainException("Escala não encontrada.");
            }

            if (escala.Status == StatusEscalaEnum.Publicada)
            {
                throw new DomainException("Esta escala está oficialmente publicada e trancada para alterações. Desbloqueie a edição da escala antes de realizar qualquer modificação.");
            }
        }

        private async Task ValidarEscalaNaoPublicadaPorItemMissaIdAsync(int itemMissaId)
        {
            var item = await _itemMissaRepository.ObterPorIdAsync(itemMissaId);
            if (item == null)
            {
                throw new DomainException("Vaga da celebração não encontrada.");
            }

            await ValidarEscalaNaoPublicadaPorMissaIdAsync(item.MissaId);
        }

        public async Task AdicionarAsync(ItemMissaAdicionarDto item)
        {
            await ValidarEscalaNaoPublicadaPorMissaIdAsync(item.MissaId);

            var itemMissaEntity = _mapper.Map<ItemMissa>(item);

            var funcao = await _funcaoRepository.ObterPorIdAsync(itemMissaEntity.FuncaoId)
                         ?? throw new DomainException("Função não encontrada.");

            var jaExisteEssaFuncaoNaMissa = await _itemMissaRepository.ExisteFuncaoNaMissaAsync(itemMissaEntity.MissaId, funcao.Id);

            if (jaExisteEssaFuncaoNaMissa && !funcao.EhMultipla)
            {
                throw new DomainException($"A função '{funcao.Nome}' não permite mais de uma escala nesta missa.");
            }

            Membro? membro = null;

            if (itemMissaEntity.MembroId.HasValue && itemMissaEntity.MembroId != 0)
            {
                membro = await _membroRepository.ObterPorIdAsync(itemMissaEntity.MembroId.Value);

                if (membro != null)
                {
                    if (await _itemMissaRepository.ExisteMembroNaMissaAsync(itemMissaEntity.MissaId, membro.Id))
                    {
                        throw new DomainException(
                            $"O membro '{membro.Nome}' já está escalado para outra função nesta missa."
                        );
                    }

                    await ValidarLimiteEscalaAsync(itemMissaEntity.MissaId, membro.Id);
                }
            }

            var missa = await _missaRepository.ObterPorMissaIdAsync(itemMissaEntity.MissaId);

            if (membro != null && missa != null)
            {
                await ValidarRestricaoEDisponibilidadeDiaEHorarioAsync(membro, missa);
            }

            await ValidarFuncaoMembroAsync(funcao, membro);

            await _itemMissaRepository.AdicionarAsync(itemMissaEntity);

            if (missa != null)
            {
                var sigla = !string.IsNullOrWhiteSpace(funcao.Abreviacao) ? funcao.Abreviacao : funcao.Nome;
                var extraMembro = membro != null ? $" com {membro.Nome}" : "";
                await _auditoriaService.RegistrarAsync(
                    missa.EscalaId,
                    TipoAcaoAuditoriaEnum.AdicionarFuncao,
                    $"adicionou a vaga {sigla} ({funcao.Nome}){extraMembro} na missa de {missa.Dia:dd/MM} às {missa.Horario:HH:mm}");
            }
        }

        public async Task UpdateAsync(ItemMissaAtualizarDto item)
        {
            var itemMissaExistente = await _itemMissaRepository.ObterPorIdAsync(item.Id);
            if (itemMissaExistente == null)
            {
                throw new DomainException($"Item da missa com ID {item.Id} não encontrado.");
            }

            await ValidarEscalaNaoPublicadaPorMissaIdAsync(itemMissaExistente.MissaId);

            var membroAnteriorId = itemMissaExistente.MembroId;
            var membroAnteriorNome = itemMissaExistente.Membro?.Nome;

            var funcao = await _funcaoRepository.ObterPorIdAsync(item.FuncaoId)
                         ?? throw new DomainException("Função não encontrada.");

            Membro? membro = null;

            if (item.MembroId.HasValue && item.MembroId != 0)
            {
                membro = await _membroRepository.ObterPorIdAsync(item.MembroId.Value);

                if (membro != null)
                {
                    if (itemMissaExistente.MembroId != membro.Id && await _itemMissaRepository.ExisteMembroNaMissaAsync(itemMissaExistente.MissaId, membro.Id))
                    {
                        throw new DomainException(
                            $"O membro '{membro.Nome}' já está escalado para outra função nesta missa."
                        );
                    }
                    await ValidarLimiteEscalaAsync(itemMissaExistente.MissaId, membro.Id, itemMissaExistente.Id);
                }
            }

            var missa = await _missaRepository.ObterPorMissaIdAsync(itemMissaExistente.MissaId);

            if (membro != null && missa != null)
            {
                await ValidarRestricaoEDisponibilidadeDiaEHorarioAsync(membro, missa);
            }

            await ValidarFuncaoMembroAsync(funcao, membro);

            itemMissaExistente.AtribuirMembro(item.MembroId);

            await _itemMissaRepository.AtualizarAsync(itemMissaExistente);

            var novoMembroId = itemMissaExistente.MembroId;
            if (missa != null && membroAnteriorId != novoMembroId)
            {
                var sigla = !string.IsNullOrWhiteSpace(funcao.Abreviacao) ? funcao.Abreviacao : funcao.Nome;
                string descricao;

                if (string.IsNullOrWhiteSpace(membroAnteriorNome) && membro != null)
                {
                    descricao = $"escalou {membro.Nome} na função {sigla} (missa de {missa.Dia:dd/MM} às {missa.Horario:HH:mm})";
                }
                else if (!string.IsNullOrWhiteSpace(membroAnteriorNome) && membro == null)
                {
                    descricao = $"removeu {membroAnteriorNome} da função {sigla} (missa de {missa.Dia:dd/MM} às {missa.Horario:HH:mm})";
                }
                else
                {
                    descricao = $"alterou a função {sigla} de {membroAnteriorNome ?? "Vazio"} para {membro?.Nome ?? "Vazio"} (missa de {missa.Dia:dd/MM} às {missa.Horario:HH:mm})";
                }

                await _auditoriaService.RegistrarAsync(
                    missa.EscalaId,
                    TipoAcaoAuditoriaEnum.AlterarMembro,
                    descricao);
            }
        }

        private async Task ValidarRestricaoEDisponibilidadeDiaEHorarioAsync(Membro membro, Missas missa)
        {
            var restricoes = await _restricaoRepository
                .ObterPorMembroIdAsync(membro.Id, missa.Dia.Month, missa.Dia.Year);

            if (restricoes?.Any(r => DateOnly.FromDateTime(r.Data) == missa.Dia) == true)
            {
                throw new DomainException(
                    $"O membro '{membro.Nome}' possui restrição para o dia {missa.Dia:dd/MM/yyyy}."
                );
            }

            if (!membro.DiasDisponiveis.Contains(missa.Dia.DayOfWeek))
            {
                string diaSemanaPt = missa.Dia.DayOfWeek switch
                {
                    DayOfWeek.Sunday => "domingo",
                    DayOfWeek.Monday => "segunda-feira",
                    DayOfWeek.Tuesday => "terça-feira",
                    DayOfWeek.Wednesday => "quarta-feira",
                    DayOfWeek.Thursday => "quinta-feira",
                    DayOfWeek.Friday => "sexta-feira",
                    DayOfWeek.Saturday => "sábado",
                    _ => missa.Dia.DayOfWeek.ToString()
                };

                throw new DomainException(
                    $"O membro '{membro.Nome}' não está disponível para servir de {diaSemanaPt}."
                );
            }

            if (!membro.HorasPreferenciais.Any(h => h.Hour == missa.Horario.Hour && h.Minute == missa.Horario.Minute))
            {
                throw new DomainException(
                    $"O membro '{membro.Nome}' não está disponível para servir no horário das {missa.Horario:HH:mm}."
                );
            }
        }

        private async Task ValidarLimiteEscalaAsync(int missaId, int membroId, int? itemMissaId = null)
        {
            var missaInfo = await _missaRepository.ObterPorMissaIdAsync(missaId);
            if (missaInfo == null)
            {
                throw new DomainException("Celebração/missa não encontrada.");
            }

            var escala = await _escalaRepository.ObterPorIdAsync(missaInfo.EscalaId);
            if (escala == null)
            {
                throw new DomainException("Escala não encontrada.");
            }

            if (escala.LimitePermitido <= 0)
                return;

            var quantidadeEscalas = await _itemMissaRepository.QuantidadeDeEscalasDoMembroNaEscalaAsync(missaInfo.EscalaId, membroId);

            if (itemMissaId.HasValue)
            {
                var itemExistente = await _itemMissaRepository.ObterPorIdAsync(itemMissaId.Value);
                if (itemExistente?.MembroId == membroId)
                {
                    // O membro já estava neste item; a contagem atual do banco já inclui este item.
                    if (quantidadeEscalas > escala.LimitePermitido)
                    {
                        throw new DomainException($"Limite atingido! Esta escala permite no máximo {escala.LimitePermitido} participações por pessoa. O membro já possui {quantidadeEscalas} missas confirmadas nesta escala mensal.");
                    }
                    return;
                }
            }

            // Novo membro sendo atribuído a este item (ou nova inserção)
            if (quantidadeEscalas >= escala.LimitePermitido)
            {
                throw new DomainException($"Limite atingido! Esta escala permite no máximo {escala.LimitePermitido} participações por pessoa. O membro já possui {quantidadeEscalas} missas confirmadas nesta escala mensal.");
            }
        }

        private async Task ValidarFuncaoMembroAsync(Funcao funcao, Membro? membro)
        {
            if (membro == null)
            {
                return;
            }

            if (membro.Cargo == CargoEnum.Coroinha && funcao.Cargo == CargoEnum.Cerimoniario)
            {
                throw new DomainException($"Essa pessoa '{membro.Nome}' não é um {funcao.Cargo} para servir nessa função.");
            }

            var todasPermissoes = await _cargoNivelFuncaoPermitidaRepository.ObterTodasAsync();

            var temPermissao = todasPermissoes.Any(p => 
                p.FuncaoId == funcao.Id &&
                ((p.Cargo == membro.Cargo && p.Nivel <= membro.Nivel) || (p.Cargo < membro.Cargo))
            );

            if (!temPermissao)
            {
                throw new DomainException(
                    $"'{membro.Nome}' não tem permissão para a função '{funcao.Nome}' com base no seu cargo ({membro.Cargo}) e nível ({membro.Nivel.ToString().Replace("Nivel", "Nível")})."
                );
            }
        }

        public async Task RemoverAsync(int id)
        {
            var item = await _itemMissaRepository.ObterPorIdAsync(id);
            if (item == null)
            {
                throw new DomainException("Vaga da celebração não encontrada.");
            }

            await ValidarEscalaNaoPublicadaPorMissaIdAsync(item.MissaId);
            var missa = await _missaRepository.ObterPorMissaIdAsync(item.MissaId);

            await _itemMissaRepository.RemoverAsync(id);

            if (missa != null)
            {
                var sigla = !string.IsNullOrWhiteSpace(item.Funcao?.Abreviacao)
                    ? item.Funcao.Abreviacao
                    : (item.Funcao?.Nome ?? "Função");
                var extraMembro = item.Membro != null ? $" (ocupada por {item.Membro.Nome})" : "";
                await _auditoriaService.RegistrarAsync(
                    missa.EscalaId,
                    TipoAcaoAuditoriaEnum.RemoverFuncao,
                    $"removeu a vaga {sigla}{extraMembro} da missa de {missa.Dia:dd/MM} às {missa.Horario:HH:mm}");
            }
        }

        public async Task AtualizarOrdemAsync(List<AtualizarOrdemItemMissaDto> itens)
        {
            Missas? missa = null;
            if (itens != null && itens.Any())
            {
                var primeiroItem = await _itemMissaRepository.ObterPorIdAsync(itens[0].Id);
                if (primeiroItem != null)
                {
                    await ValidarEscalaNaoPublicadaPorMissaIdAsync(primeiroItem.MissaId);
                    missa = await _missaRepository.ObterPorMissaIdAsync(primeiroItem.MissaId);
                }
            }

            var entidades = itens!
                .Select(x => new ItemMissa(
                    x.Id,
                    x.Ordem))
                .ToList();

            await _itemMissaRepository.AtualizarOrdemItensMissa(entidades);

            if (missa != null)
            {
                await _auditoriaService.RegistrarAsync(
                    missa.EscalaId,
                    TipoAcaoAuditoriaEnum.ReordenarFuncoes,
                    $"reordenou as funções da missa de {missa.Dia:dd/MM} às {missa.Horario:HH:mm}");
            }
        }

        public async Task AtualizarAsync(ItemMissaAtualizarDto item)
        {
            await UpdateAsync(item);
        }
    }
}
