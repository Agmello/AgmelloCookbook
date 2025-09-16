using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Modules.Instructions.Domain;

namespace Modules.Courses.Application.Dtos
{
    public class AddInstructionDto
    {
        public string Description { get; set; }
        public string Title { get; set; }

        List<AddIngredienceDto> Ingrediences { get; set; } = new List<AddIngredienceDto>();

        public Instruction ToInstruction()
        {
            return new Instruction
            {
                Description = this.Description,
                Title = this.Title,
                Ingrediences = this.Ingrediences.Select(i => i.ToIngredience()).ToList()
            };
        }
    }
}
