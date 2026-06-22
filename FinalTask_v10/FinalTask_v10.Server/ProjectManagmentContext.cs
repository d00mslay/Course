using FinalTask_v10.Server.Schemas;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace FinalTask_v10.Server
{
    public class ProjectManagmentContext : DbContext
    {
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<Schemas.Task> Tasks => Set<Schemas.Task>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Plan> Plans => Set<Plan>();
        public ProjectManagmentContext(DbContextOptions<ProjectManagmentContext> options)
    : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=ProjectManagment;Username=postgres;Password=1234");
        //}
    }
}

