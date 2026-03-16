using Microsoft.EntityFrameworkCore;
using EncurtadorLinks.Api.Dominio;

namespace EncurtadorLinks.Api.Infraestrutura;

public class DbPrincipal : DbContext
{
    public DbPrincipal(DbContextOptions<DbPrincipal> options) : base(options) { }

    public DbSet<UrlEncurtada> Urls { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UrlEncurtada>(entity =>
        {
            entity.ToTable("UrlsEncurtadas");
            
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.UrlOriginal)
                .IsRequired();
            
            entity.Property(e => e.CodigoCurto)
                .IsRequired()
                .HasMaxLength(20);
                
            entity.Property(e => e.CriadoEm)
                .IsRequired();

            entity.HasIndex(e => e.CodigoCurto)
                .IsUnique();
        });
    }
}
