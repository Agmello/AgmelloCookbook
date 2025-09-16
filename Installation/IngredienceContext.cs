using Microsoft.EntityFrameworkCore;
using Modules.Ingrediences.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Installation
{
    internal class IngredienceContext : ContextBase<Ingredience>
    {
        public IngredienceContext() : base()
        {
        }

        public override string TableName => "Ingrediences";

        public override void Relationships(ModelBuilder builder)
        {
            // Define relationships specific to Ingredience here if needed
            builder.Entity<Ingredience>()
                .Property(i => i.Id)
                .ValueGeneratedOnAdd()
                .UseIdentityColumn();

            builder.Entity<Ingredience>()
                .Property(i => i.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Entity<Ingredience>()
                .Property(i => i.Unit)
                .HasColumnType("Int");

            builder.Entity<Ingredience>()
                .Property(i => i.Quantity)
                .HasColumnType("decimal(10,2)");

        }
    }
}
