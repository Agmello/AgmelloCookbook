using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Modules.Courses.Domain;

namespace Installation
{
    internal class CourseContext : ContextBase<Course>
    {
        public CourseContext() : base()
        {
        }
        public override string TableName => "Courses";
        public override void Relationships(ModelBuilder builder)
        {
            builder.Entity<Course>()
                .HasMany(c => c.Instructions)
                .WithOne(i => i.Course)
                .HasForeignKey(i => i.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Course>()
                .Property(i => i.Id)
                .ValueGeneratedOnAdd()
                .UseIdentityColumn();

            builder.Entity<Course>()
                .Property(c => c.Title)
                .HasMaxLength(200);
        }
    }
}
