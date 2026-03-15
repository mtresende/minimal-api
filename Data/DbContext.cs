using Microsoft.EntityFrameworkCore;
using PersistenciaDeDados.Models;

namespace PersistenciaDeDados.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) :base(options) {}

        public DbSet<Produto> Produtos { get; set; }
    }
}