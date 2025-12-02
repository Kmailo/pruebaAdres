using GestorAdquisiciones.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestorAdquisiciones.Infrastructure.Context;

public class PersistenceContext : DbContext
{
    public PersistenceContext(DbContextOptions<PersistenceContext> options) : base(options) { }

    public DbSet<Adquisicion> Adquisiciones { get; set; }
    public DbSet<HistorialAdquisicion> HistorialAdquisiciones { get; set; }
}

