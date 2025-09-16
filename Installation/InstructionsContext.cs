using Microsoft.EntityFrameworkCore;
using Modules.Instructions.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Installation
{
    internal class InstructionsContext : ContextBase<Instruction>
    {
        public InstructionsContext() : base()
        {
        }
        public override string TableName => "Instructions";
        public override void Relationships(ModelBuilder builder)
        {
            builder.Entity<Instruction>()
                .HasMany(i => i.Ingrediences)
                .WithOne(ing => ing.Instruction)
                .HasForeignKey(ing => ing.InstructionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Instruction>()
                .Property(i => i.Id)
                .ValueGeneratedOnAdd()
                .UseIdentityColumn();

            builder.Entity<Instruction>()
                .Property(i => i.Description)
                .IsRequired();
        }
    }
}
