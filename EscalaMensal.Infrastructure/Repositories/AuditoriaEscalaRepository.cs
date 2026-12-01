using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EscalaMensal.Domain.Entities;
using EscalaMensal.Domain.Interfaces;
using EscalaMensal.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace EscalaMensal.Infrastructure.Repositories
{
    public class AuditoriaEscalaRepository : IAuditoriaEscalaRepository
    {
        private readonly AppDbContext _context;

        public AuditoriaEscalaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(AuditoriaEscala auditoria)
        {
            await _context.AuditoriasEscala.AddAsync(auditoria);
            await _context.SaveChangesAsync();
        }

        public async Task<List<AuditoriaEscala>> ObterPorEscalaIdAsync(int escalaId, int limite = 200)
        {
            return await _context.AuditoriasEscala
                .AsNoTracking()
                .Where(a => a.EscalaId == escalaId)
                .OrderByDescending(a => a.DataHora)
                .ThenByDescending(a => a.Id)
                .Take(limite)
                .ToListAsync();
        }
    }
}
