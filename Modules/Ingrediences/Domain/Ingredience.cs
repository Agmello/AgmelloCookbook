using Modules.Common.Enums;
using Modules.Instructions.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modules.Ingrediences.Domain
{
    public class Ingredience
    {
        public int Id { get; set; }
        public int InstructionId { get; set; }
        public string Name { get; set; }
        public double Quantity { get; set; }
        public Units Unit { get; set; }
        public Instruction Instruction { get; set; } = null;
    }
}
