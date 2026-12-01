using EscalaMensal.API.Extensions;
using EscalaMensal.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace EscalaMensal.API.Services
{
    public class UsuarioAtualService : IUsuarioAtualService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UsuarioAtualService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int? ObterUsuarioId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null || user.Identity?.IsAuthenticated != true)
                return null;

            var id = user.ObterUsuarioId();
            return id > 0 ? id : null;
        }

        public string ObterUsuarioNome()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null || user.Identity?.IsAuthenticated != true)
                return "Sistema";

            var nome = user.ObterNome();
            return string.IsNullOrWhiteSpace(nome) ? "Usuário" : nome;
        }
    }
}
