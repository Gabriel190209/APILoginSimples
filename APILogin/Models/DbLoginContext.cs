using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace APILogin.Models;

public partial class DbLoginContext : DbContext
{
    public DbLoginContext()
    {
    }

    public DbLoginContext(DbContextOptions<DbLoginContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Login> Logins { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=EDU914LAB2PC33\\SQLSERVER; Initial Catalog=dbLogin; TrustServerCertificate=true; User Id=sa; Password=sqlserver");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Login>(entity =>
        {
            entity.ToTable("Login");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
