using Microsoft.EntityFrameworkCore;
using ATCauaLealC.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace ATCauaLealC.Data;

public class ATCauaLealCContext : IdentityDbContext
{
    public ATCauaLealCContext(DbContextOptions<ATCauaLealCContext> options)
        : base(options)
    {
    }
    
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<PaisDestino> PaisesDestino { get; set; }
    public DbSet<CidadeDestino> CidadesDestino { get; set; }
    public DbSet<PacoteTuristico> PacotesTuristicos { get; set; }
    public DbSet<Reserva> Reservas { get; set; }
}