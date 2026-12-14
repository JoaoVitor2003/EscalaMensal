using EscalaMensal.Domain.Entities;
using EscalaMensal.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace EscalaMensal.Infrastructure.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Membro> Membros { get; set; }
        public DbSet<Escala> Escalas { get; set; }
        public DbSet<Missas> Missas { get; set; }
        public DbSet<ItemMissa> ItensMissa { get; set; }
        public DbSet<Funcao> Funcoes { get; set; }
        public DbSet<Restricao> Restricoes { get; set; }
        public DbSet<CargoNivelFuncaoPermitida> CargoNivelFuncaoPermitidas { get; set; }
        public DbSet<HistoricoEscala> HistoricosEscala { get; set; }
        public DbSet<HistoricoMissa> HistoricosMissa { get; set; }
        public DbSet<HistoricoItemMissa> HistoricosItemMissa { get; set; }
        public DbSet<Configuracao> Configuracoes { get; set; }
        public DbSet<HorarioFixo> HorariosFixos { get; set; }
        public DbSet<MissaPadrao> MissasPadrao { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<EscalaCompartilhamento> EscalaCompartilhamentos { get; set; }
        public DbSet<Paroquia> Paroquias { get; set; }
        public DbSet<UsuarioParoquia> UsuarioParoquias { get; set; }
        public DbSet<SolicitacaoAcessoParoquia> SolicitacoesAcessoParoquia { get; set; }
        public DbSet<ReivindicacaoParoquia> ReivindicacoesParoquia { get; set; }
        public DbSet<AuditoriaEscala> AuditoriasEscala { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Membro>()
                .HasOne(u => u.MembroVinculado)
                .WithMany()
                .HasForeignKey(u => u.MembroVinculadoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Escala>()
                .Property(e => e.LimitePermitido)
                .HasDefaultValue(3);

            modelBuilder.Entity<Escala>()
                .Property(e => e.Status)
                .HasDefaultValue(StatusEscalaEnum.Rascunho);

            modelBuilder.Entity<Escala>()
                .Property(e => e.CodigoPublico)
                .HasMaxLength(32);

            modelBuilder.Entity<Escala>()
                .HasIndex(e => e.CodigoPublico);

            modelBuilder.Entity<Escala>()
                .HasOne(e => e.CriadoPorUsuario)
                .WithMany()
                .HasForeignKey(e => e.CriadoPorUsuarioId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Escala>()
                .HasMany(e => e.Missas)
                .WithOne(m => m.Escala)
                .HasForeignKey(m => m.EscalaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ItemMissa>()
                .HasOne(i => i.Missa)
                .WithMany(e => e.ItensMissa)
                .HasForeignKey(i => i.MissaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ItemMissa>()
                .HasOne(i => i.Membro)
                .WithMany()
                .HasForeignKey(i => i.MembroId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HistoricoEscala>()
                .HasMany(h => h.HistoricoMissas)
                .WithOne(m => m.HistoricoEscala)
                .HasForeignKey(m => m.HistoricoEscalaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<HistoricoMissa>()
                .HasMany(m => m.HistoricoItensMissa)
                .WithOne(i => i.HistoricoMissa)
                .HasForeignKey(i => i.HistoricoMissaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<HistoricoItemMissa>()
                .HasOne(i => i.Membro)
                .WithMany()
                .HasForeignKey(i => i.MembroId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HistoricoItemMissa>()
                .HasOne(i => i.Funcao)
                .WithMany()
                .HasForeignKey(i => i.FuncaoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CargoNivelFuncaoPermitida>()
                .HasIndex(c => new { c.Cargo, c.Nivel, c.FuncaoId })
                .IsUnique();

            modelBuilder.Entity<MissaPadrao>()
                .HasMany(m => m.Funcoes)
                .WithMany();

            modelBuilder.Entity<Membro>().HasData(
    new { Id = 1, Nome = "João", Nivel = NivelEnum.Nivel3, Cargo = CargoEnum.Cerimoniario, Ativo = true, HorasPreferenciaisRaw = "10:00", DiasDisponiveisRaw = "Saturday", LimitePermitido = 3 },
    new { Id = 2, Nome = "Pedro", Nivel = NivelEnum.Nivel2, Cargo = CargoEnum.Cerimoniario, Ativo = false, HorasPreferenciaisRaw = "07:30", DiasDisponiveisRaw = "Wednesday,Thursday,Saturday", LimitePermitido = 3 },
    new { Id = 3, Nome = "Anna", Nivel = NivelEnum.Nivel2, Cargo = CargoEnum.Cerimoniario, Ativo = false, HorasPreferenciaisRaw = "07:30", DiasDisponiveisRaw = "Wednesday,Thursday,Saturday", LimitePermitido = 3 },
    new { Id = 4, Nome = "Maria", Nivel = NivelEnum.Nivel1, Cargo = CargoEnum.Coroinha, Ativo = false, HorasPreferenciaisRaw = "07:30", DiasDisponiveisRaw = "Wednesday,Thursday,Saturday", LimitePermitido = 3 }
);

            modelBuilder.Entity<Funcao>().HasData(
                new Funcao(1, "Cerimoniário Geral", true)
                {
                    Abreviacao = "CG",
                    Cargo = CargoEnum.Cerimoniario,
                    NivelMinimo = NivelEnum.Nivel3
                },
                new Funcao(2, "Cerimoniário Auxiliar 1", false)
                {
                    Abreviacao = "CA1",
                    Cargo = CargoEnum.Cerimoniario,
                    NivelMinimo = NivelEnum.Nivel1
                },
                new Funcao(3, "Cerimoniário Auxiliar 2", false)
                {
                    Abreviacao = "CA2",
                    Cargo = CargoEnum.Cerimoniario,
                    NivelMinimo = NivelEnum.Nivel1
                },
                new Funcao(4, "Librífero", true)
                {
                    Abreviacao = "Li",
                    Cargo = CargoEnum.Cerimoniario,
                    NivelMinimo = NivelEnum.Nivel3
                },
                new Funcao(5, "Leitor", false)
                {
                    Abreviacao = "L",
                    Cargo = CargoEnum.Coroinha,
                    NivelMinimo = NivelEnum.Nivel2
                },
                new Funcao(6, "Ceroferário", false)
                {
                    Abreviacao = "Ce",
                    Cargo = CargoEnum.Coroinha,
                    NivelMinimo = NivelEnum.Nivel3
                },
                new Funcao(8, "Cruciferário", false)
                {
                    Abreviacao = "Cr",
                    Cargo = CargoEnum.Coroinha,
                    NivelMinimo = NivelEnum.Nivel2
                },
                new Funcao(9, "Ofertório", false)
                {
                    Abreviacao = "O",
                    Cargo = CargoEnum.Coroinha,
                    NivelMinimo = NivelEnum.Nivel1
                },
                new Funcao(10, "Turibulo", false)
                {
                    Abreviacao = "T",
                    Cargo = CargoEnum.Cerimoniario,
                    NivelMinimo = NivelEnum.Nivel2
                },
                new Funcao(11, "Naveta", false)
                {
                    Abreviacao = "N",
                    Cargo = CargoEnum.Coroinha,
                    NivelMinimo = NivelEnum.Nivel1
                },
                new Funcao(12, "Cerimoniário de Procissão", false)
                {
                    Abreviacao = "CP",
                    Cargo = CargoEnum.Cerimoniario,
                    NivelMinimo = NivelEnum.Nivel1
                }
            );

            modelBuilder.Entity<Configuracao>().HasData(
                new Configuracao("MaxNivel", "3")
            );

            modelBuilder.Entity<HorarioFixo>().HasData(
                new { Id = 1, Horario = new TimeOnly(7, 30) },
                new { Id = 2, Horario = new TimeOnly(9, 0) },
                new { Id = 3, Horario = new TimeOnly(11, 0) },
                new { Id = 4, Horario = new TimeOnly(19, 0) }
            );

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Nome).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Telefone).IsRequired().HasMaxLength(20);
                entity.Property(u => u.SenhaHash).IsRequired().HasMaxLength(255);
                entity.Property(u => u.StatusAprovacao).IsRequired();
                entity.Property(u => u.Perfil).IsRequired();
                entity.Property(u => u.DataCriacao).IsRequired();
                entity.Property(u => u.SessaoAtivaId).HasMaxLength(100);

                entity.HasOne(u => u.AprovadoPor)
                      .WithMany()
                      .HasForeignKey(u => u.AprovadoPorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<EscalaCompartilhamento>(entity =>
            {
                entity.ToTable("EscalaCompartilhamentos");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CodigoAcesso).IsRequired().HasMaxLength(50);
                entity.Property(e => e.DataCriacao).IsRequired();

                entity.HasOne(e => e.Escala)
                      .WithMany()
                      .HasForeignKey(e => e.EscalaId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Usuario)
                      .WithMany()
                      .HasForeignKey(e => e.UsuarioId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.CriadoPorUsuario)
                      .WithMany()
                      .HasForeignKey(e => e.CriadoPorUsuarioId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Paroquia>(entity =>
            {
                entity.ToTable("Paroquias");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Nome).IsRequired().HasMaxLength(150);
                entity.Property(p => p.Cidade).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Estado).IsRequired().HasMaxLength(50);
                entity.Property(p => p.Bairro).HasMaxLength(100);
                entity.Property(p => p.Endereco).HasMaxLength(255);
                entity.Property(p => p.CodigoAcesso).IsRequired().HasMaxLength(50);
                entity.HasIndex(p => p.CodigoAcesso);

                entity.HasOne(p => p.CriadoPorUsuario)
                      .WithMany()
                      .HasForeignKey(p => p.CriadoPorUsuarioId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<UsuarioParoquia>(entity =>
            {
                entity.ToTable("UsuarioParoquias");
                entity.HasKey(up => up.Id);
                entity.HasIndex(up => new { up.UsuarioId, up.ParoquiaId }).IsUnique();

                entity.HasOne(up => up.Usuario)
                      .WithMany()
                      .HasForeignKey(up => up.UsuarioId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(up => up.Paroquia)
                      .WithMany(p => p.UsuariosParoquia)
                      .HasForeignKey(up => up.ParoquiaId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<SolicitacaoAcessoParoquia>(entity =>
            {
                entity.ToTable("SolicitacoesAcessoParoquia");
                entity.HasKey(s => s.Id);

                entity.HasOne(s => s.Usuario)
                      .WithMany()
                      .HasForeignKey(s => s.UsuarioId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(s => s.Paroquia)
                      .WithMany()
                      .HasForeignKey(s => s.ParoquiaId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(s => s.RespondidoPorUsuario)
                      .WithMany()
                      .HasForeignKey(s => s.RespondidoPorUsuarioId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ReivindicacaoParoquia>(entity =>
            {
                entity.ToTable("ReivindicacoesParoquia");
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Justificativa).IsRequired();
                entity.Property(r => r.TelefoneContato).IsRequired().HasMaxLength(50);

                entity.HasOne(r => r.Usuario)
                      .WithMany()
                      .HasForeignKey(r => r.UsuarioId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(r => r.Paroquia)
                      .WithMany()
                      .HasForeignKey(r => r.ParoquiaId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Funcao>()
                .HasOne(f => f.Paroquia)
                .WithMany(p => p.Funcoes)
                .HasForeignKey(f => f.ParoquiaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Membro>()
                .HasOne(m => m.Paroquia)
                .WithMany(p => p.Membros)
                .HasForeignKey(m => m.ParoquiaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Escala>()
                .HasOne(e => e.Paroquia)
                .WithMany(p => p.Escalas)
                .HasForeignKey(e => e.ParoquiaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<HorarioFixo>()
                .HasOne(h => h.Paroquia)
                .WithMany(p => p.HorariosFixos)
                .HasForeignKey(h => h.ParoquiaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MissaPadrao>()
                .HasOne(mp => mp.Paroquia)
                .WithMany(p => p.MissasPadrao)
                .HasForeignKey(mp => mp.ParoquiaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AuditoriaEscala>(entity =>
            {
                entity.ToTable("AuditoriasEscala");
                entity.HasKey(a => a.Id);
                entity.Property(a => a.UsuarioNome).IsRequired().HasMaxLength(120);
                entity.Property(a => a.Descricao).IsRequired().HasMaxLength(500);
                entity.Property(a => a.TipoAcao).IsRequired();
                entity.Property(a => a.DataHora).IsRequired();
                entity.HasIndex(a => new { a.EscalaId, a.DataHora });

                entity.HasOne(a => a.Escala)
                      .WithMany()
                      .HasForeignKey(a => a.EscalaId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

    }

}
