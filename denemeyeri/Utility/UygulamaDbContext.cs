using denemeyeri.Models;
using Microsoft.EntityFrameworkCore;

namespace denemeyeri.Utility
{
    public class UygulamaDbContext: DbContext
    {
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext>options): base(options) { }

        public DbSet<Products> Products { get; set; }
    }
}
