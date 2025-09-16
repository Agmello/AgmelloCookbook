using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Modules.Courses.Domain;
using Modules.Ingrediences.Domain;
using Modules.Instructions.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Installation
{
    internal class DbHandler : DbContext
    {
        CourseContext Course;
        InstructionsContext Instructions;
        IngredienceContext Ingredience;

        public DbHandler()
        {
            Course = new CourseContext();
            Instructions = new InstructionsContext();
            Ingredience = new IngredienceContext();

            Set<Course>();
            Set<Instruction>();
            Set<Ingredience>();
        }
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=localhost;Database=AgmelloCookbook;Trusted_Connection=True;TrustServerCertificate=True");

        }
        override protected void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            Handle(builder);
        }
        public void Handle(ModelBuilder builder)
        {
            Course.Table(builder);
            Instructions.Table(builder);
            Ingredience.Table(builder);

            Course.Relationships(builder);
            Instructions.Relationships(builder);
            Ingredience.Relationships(builder);
        }
    }
}
