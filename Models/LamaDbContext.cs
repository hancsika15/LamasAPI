using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LamasAPI.Models;

public partial class LamaDbContext : DbContext
{
    public LamaDbContext()
    {
    }

    public LamaDbContext(DbContextOptions<LamaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Llama> Llamas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=llamasDB;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Llama>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__llama__3213E83F2916CED6");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
