using AutoMapper;
using EscalaMensal.Application.DTOs.Missa;
using EscalaMensal.Application.Interfaces;
using EscalaMensal.Domain.Entities;
using EscalaMensal.Domain.Enums;
using EscalaMensal.Domain.Interfaces;
using EscalaMensal.Domain.Exceptions;

namespace EscalaMensal.Application.Services
{
    public class MissasService : IMissasService
    {
        private readonly IMissasRepository _missaRepository;
        private readonly IFuncaoRepository _funcaoRepository;
        private readonly IEscalaRepository _escalaRepository;
        private readonly IMapper _mapper;
        private readonly IAuditoriaEscalaService _auditoriaService;

        public MissasService(IMissasRepository missaRepository, 
                            IFuncaoRepository funcaoRepository, 
                            IEscalaRepository escalaRepository,
                            IMapper mapper,
                            IAuditoriaEscalaService auditoriaService)
        {
            _missaRepository = missaRepository;
            _funcaoRepository = funcaoRepository;
            _escalaRepository = escalaRepository;
            _mapper = mapper;
            _auditoriaService = auditoriaService;
        }

        public async Task<MissasDto> AdicionarAsync(MissaAdicionarDto missa)
        {
            var escala = await _escalaRepository.ObterPorIdAsync(missa.EscalaId);
            if (escala == null)
            {
                throw new DomainException("Escala não encontrada.");
            }

            if (escala.Status == StatusEscalaEnum.Publicada)
            {
                throw new DomainException("Não é possível adicionar celebrações a uma escala oficialmente publicada. Desbloqueie a edição da escala antes de realizar alterações.");
            }

            if (missa.Dia < escala.DataInicio || missa.Dia > escala.DataFim)
            {
                throw new DomainException($"A data da missa ({missa.Dia.ToShortDateString()}) está fora do intervalo da escala ({escala.DataInicio.ToShortDateString()} até {escala.DataFim.ToShortDateString()}).");
            }

            var missaEntity = _mapper.Map<Missas>(missa);
            var missaExistente = await _missaRepository.ExistePorDiaHorarioEscalaAsync(missa.Dia, missa.Horario, missa.EscalaId);
            if (missaExistente)
            {
                throw new DomainException("Já existe uma missa cadastrada para o mesmo dia, horário nessa escala.");  
            }

            var funcoesObrigatorias = await _funcaoRepository.ObterObrigatoriasAsync();
            foreach (var funcao in funcoesObrigatorias)
            {
                missaEntity.ItensMissa.Add(new ItemMissa(missaId: 0, funcaoId: funcao.Id));
            }

            await _missaRepository.AdicionarAsync(missaEntity);

            await _auditoriaService.RegistrarAsync(
                missa.EscalaId,
                TipoAcaoAuditoriaEnum.AdicionarMissa,
                $"adicionou a missa de {missa.Dia:dd/MM/yyyy} às {missa.Horario:HH:mm}");

            return _mapper.Map<MissasDto>(missaEntity);
        }

        public async Task AtualizarAsync(MissaAtualizarDto missa)
        {
            var escala = await _escalaRepository.ObterPorIdAsync(missa.EscalaId);
            if (escala == null)
            {
                throw new DomainException("Escala não encontrada.");
            }

            if (escala.Status == StatusEscalaEnum.Publicada)
            {
                throw new DomainException("Não é possível alterar celebrações de uma escala oficialmente publicada. Desbloqueie a edição da escala antes de realizar alterações.");
            }

            if (missa.Dia < escala.DataInicio || missa.Dia > escala.DataFim)
            {
                throw new DomainException($"A data da missa ({missa.Dia.ToShortDateString()}) está fora do intervalo da escala ({escala.DataInicio.ToShortDateString()} até {escala.DataFim.ToShortDateString()}).");
            }

            var missaExistente = await _missaRepository.ExistePorDiaHorarioEscalaAsync(missa.Dia, missa.Horario, missa.EscalaId);
            if (missaExistente)
            {
                throw new DomainException("Já existe uma missa cadastrada para o mesmo dia, horário nessa escala.");  
            }
            var missaEntity = _mapper.Map<Missas>(missa);
            await _missaRepository.AtualizarAsync(missaEntity);
        }

        public async Task<MissasDto?> ObterPorMissaIdAsync(int missaId)
        {
            var missa = await _missaRepository.ObterPorMissaIdAsync(missaId);
            if (missa == null) return null;
            var dto = _mapper.Map<MissasDto>(missa);
            return dto;
        }

        public async Task RemoverAsync(int id)
        {
            var missa = await _missaRepository.ObterPorMissaIdAsync(id);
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
                throw new DomainException("Não é possível remover celebrações de uma escala oficialmente publicada. Desbloqueie a edição da escala antes de realizar alterações.");
            }

            await _missaRepository.RemoverAsync(id);

            await _auditoriaService.RegistrarAsync(
                missa.EscalaId,
                TipoAcaoAuditoriaEnum.RemoverMissa,
                $"excluiu a missa de {missa.Dia:dd/MM/yyyy} às {missa.Horario:HH:mm}");
        }
    }
}
