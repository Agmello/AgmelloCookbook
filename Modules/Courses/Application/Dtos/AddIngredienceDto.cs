using Modules.Common.Enums;
using Modules.Ingrediences.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modules.Courses.Application.Dtos
{
    public class AddIngredienceDto
    {
        public string Name { get; set; }
        public double Quantity { get; set; }
        public Units Unit { get; set; }

        public Ingredience ToIngredience()
        {
            return new Domain.Ingredience
            {
                Name = this.Name,
                Quantity = this.Quantity,
                Unit = this.Unit
            };
        }
    }
}
