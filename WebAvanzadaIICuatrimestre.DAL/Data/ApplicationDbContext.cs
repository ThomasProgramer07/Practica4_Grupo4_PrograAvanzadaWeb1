using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using WebAvanzadaIICuatrimestre.DAL.Entidades;

namespace WebAvanzadaIICuatrimestre.DAL.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }



    public virtual DbSet<Estudiante> Estudiantes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        // Intentionally left blank. Configure the provider externally.
        {
            if (!optionsBuilder.IsConfigured)
            {
                // No-op: connection configured via DI in application.
            }
        }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.Entity<Estudiante>(entity =>
        {
            entity.ToTable("Estudiante");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Apellido2).HasDefaultValue("Sin apellido");
        });


        OnModelCreatingPartial(modelBuilder);
    }




    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
