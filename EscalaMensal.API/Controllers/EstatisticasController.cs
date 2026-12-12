using EscalaMensal.API.Extensions;
using EscalaMensal.Application.DTOs.Estatisticas;
using EscalaMensal.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace EscalaMensal.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class EstatisticasController : ControllerBase
    {
        private readonly IEstatisticasService _estatisticasService;

        public EstatisticasController(IEstatisticasService estatisticasService)
        {
            _estatisticasService = estatisticasService;
        }

        [HttpGet]
        public async Task<ActionResult<EstatisticasPastoraisDto>> ObterEstatisticas(
            [FromQuery] int? ano,
            [FromQuery] int? mes,
            [FromQuery] int? paroquiaId = null)
        {
            var anoEfetivo = ano ?? DateTime.Today.Year;
            if (mes.HasValue && (mes.Value < 1 || mes.Value > 12))
            {
                return BadRequest(new { error = "Mês inválido. Informe um valor entre 1 e 12." });
            }

            var idAutenticado = User.ObterUsuarioId();
            var perfilAutenticado = (int)User.ObterPerfil();

            var resultado = await _estatisticasService.ObterEstatisticasAsync(
                anoEfetivo,
                mes,
                paroquiaId,
                idAutenticado,
                perfilAutenticado);

            return Ok(resultado);
        }
    }
}
