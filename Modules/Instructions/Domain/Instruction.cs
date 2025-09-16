using Modules.Courses.Domain;
using Modules.Ingrediences.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modules.Instructions.Domain
{
    public class Instruction
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public List<Ingredience> Ingrediences { get; set; } = new List<Ingredience>();
        public Course Course { get; set; } = null;
    }
}
