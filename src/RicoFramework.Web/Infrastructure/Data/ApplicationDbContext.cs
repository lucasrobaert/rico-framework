using System.Data.Entity;
using Microsoft.AspNet.Identity.EntityFramework;
using RicoFramework.Web.Domain.Entities;
using RicoFramework.Web.Domain.Identity;

namespace RicoFramework.Web.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("DefaultConnection", throwIfV1Schema: false)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<ContaBancaria> ContasBancarias { get; set; }
        public DbSet<CartaoCredito> CartoesCredito { get; set; }
        public DbSet<Fatura> Faturas { get; set; }
        public DbSet<ItemFatura> ItensFatura { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Lancamento> Lancamentos { get; set; }
        public DbSet<RegraRecorrencia> RegrasRecorrencia { get; set; }
        public DbSet<Orcamento> Orcamentos { get; set; }
        public DbSet<MetaFinanceira> MetasFinanceiras { get; set; }
        public DbSet<AporteMeta> AportesMeta { get; set; }

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Usuario -> filhos diretos (caminho unico de cascade a partir de Usuario para cada arvore)
            modelBuilder.Entity<ContaBancaria>()
                .HasRequired(c => c.Usuario)
                .WithMany(u => u.Contas)
                .HasForeignKey(c => c.UsuarioId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<CartaoCredito>()
                .HasRequired(c => c.Usuario)
                .WithMany(u => u.Cartoes)
                .HasForeignKey(c => c.UsuarioId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<MetaFinanceira>()
                .HasRequired(m => m.Usuario)
                .WithMany(u => u.Metas)
                .HasForeignKey(m => m.UsuarioId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<AporteMeta>()
                .HasRequired(a => a.MetaFinanceira)
                .WithMany(m => m.Aportes)
                .HasForeignKey(a => a.MetaFinanceiraId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Orcamento>()
                .HasRequired(o => o.Usuario)
                .WithMany(u => u.Orcamentos)
                .HasForeignKey(o => o.UsuarioId)
                .WillCascadeOnDelete(true);

            // Orcamento -> Categoria: sem cascade (categoria e catalogo global/compartilhado)
            modelBuilder.Entity<Orcamento>()
                .HasRequired(o => o.Categoria)
                .WithMany(c => c.Orcamentos)
                .HasForeignKey(o => o.CategoriaId)
                .WillCascadeOnDelete(false);

            // CartaoCredito -> Fatura -> ItemFatura: cadeia unica, cascade ok
            modelBuilder.Entity<Fatura>()
                .HasRequired(f => f.CartaoCredito)
                .WithMany(c => c.Faturas)
                .HasForeignKey(f => f.CartaoCreditoId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<ItemFatura>()
                .HasRequired(i => i.Fatura)
                .WithMany(f => f.Itens)
                .HasForeignKey(i => i.FaturaId)
                .WillCascadeOnDelete(true);

            // ItemFatura -> Categoria: sem cascade
            modelBuilder.Entity<ItemFatura>()
                .HasRequired(i => i.Categoria)
                .WithMany(c => c.ItensFatura)
                .HasForeignKey(i => i.CategoriaId)
                .WillCascadeOnDelete(false);

            // Categoria self-referencing: SQL Server nao permite cascade em auto-relacionamento
            modelBuilder.Entity<Categoria>()
                .HasOptional(c => c.CategoriaPai)
                .WithMany(c => c.Subcategorias)
                .HasForeignKey(c => c.CategoriaPaiId)
                .WillCascadeOnDelete(false);

            // ContaBancaria -> Lancamento (origem): unico caminho de cascade permitido para Lancamento
            modelBuilder.Entity<Lancamento>()
                .HasRequired(l => l.ContaBancariaOrigem)
                .WithMany(c => c.LancamentosOrigem)
                .HasForeignKey(l => l.ContaBancariaOrigemId)
                .WillCascadeOnDelete(true);

            // ContaBancaria -> Lancamento (destino, transferencias): sem cascade, evita multiplos caminhos
            modelBuilder.Entity<Lancamento>()
                .HasOptional(l => l.ContaBancariaDestino)
                .WithMany(c => c.LancamentosDestino)
                .HasForeignKey(l => l.ContaBancariaDestinoId)
                .WillCascadeOnDelete(false);

            // Lancamento -> Categoria: sem cascade
            modelBuilder.Entity<Lancamento>()
                .HasRequired(l => l.Categoria)
                .WithMany(c => c.Lancamentos)
                .HasForeignKey(l => l.CategoriaId)
                .WillCascadeOnDelete(false);

            // ContaBancaria -> RegraRecorrencia: cascade (unico caminho)
            modelBuilder.Entity<RegraRecorrencia>()
                .HasRequired(r => r.ContaBancaria)
                .WithMany(c => c.RegrasRecorrencia)
                .HasForeignKey(r => r.ContaBancariaId)
                .WillCascadeOnDelete(true);

            // RegraRecorrencia -> Categoria: sem cascade
            modelBuilder.Entity<RegraRecorrencia>()
                .HasRequired(r => r.Categoria)
                .WithMany()
                .HasForeignKey(r => r.CategoriaId)
                .WillCascadeOnDelete(false);

            // RegraRecorrencia -> Lancamento: sem cascade. ContaBancaria ja cascateia direto para
            // Lancamento (origem); cascatear tambem via RegraRecorrencia criaria multiplos caminhos
            // de cascade para a mesma tabela (erro do SQL Server).
            modelBuilder.Entity<Lancamento>()
                .HasOptional(l => l.RegraRecorrencia)
                .WithMany(r => r.Lancamentos)
                .HasForeignKey(l => l.RegraRecorrenciaId)
                .WillCascadeOnDelete(false);
        }
    }
}
