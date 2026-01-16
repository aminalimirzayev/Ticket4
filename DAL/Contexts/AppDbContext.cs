using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimulationPractice.Models;

namespace SimulationPractice.DAL.Contexts
{
    public class AppDbContext : DbContext
    {
       
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        { 
        }

        public DbSet<Designation> Designations { get; set; }
        public DbSet<Worker> Workers { get; set; }

     
    }
}
    