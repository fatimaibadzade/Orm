using Microsoft.EntityFrameworkCore;
using MyProject.Entity.Entity;

namespace MyProject.DataAccess.Context
{
    public class MyProjectContexts : DbContext
    {
        public DbSet<Department> MyProperty { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\ProjectModels;Initial Catalog=master;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
            base.OnConfiguring(optionsBuilder);
        }
    }
}
