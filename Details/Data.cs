using List.Models;
using Microsoft.EntityFrameworkCore;

namespace List.Details
{
    public class ListDbContext : DbContext
    {
      
        public DbSet<Item> items { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ListDB;Trusted_connection=true;", opt =>
            {
                opt.MigrationsAssembly("List");

            });
        }
    }

}
