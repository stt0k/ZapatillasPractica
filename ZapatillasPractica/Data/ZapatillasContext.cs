using Microsoft.EntityFrameworkCore;
using ZapatillasPractica.Models;
using System.Collections.Generic;

namespace MvcCorePaginacionRegistros.Data
{
    public class ZapatillasContext : DbContext
    {
        public ZapatillasContext(DbContextOptions<ZapatillasContext> options) : base(options) { }
        public DbSet<Zapatilla> Zapatillas { get; set; }
        public DbSet<ImagenZapatilla> Imagenes { get; set; }
    }
}
