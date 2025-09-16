using Modules.Instructions.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modules.Courses.Domain
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int DurationInMinutes { get; set; }
        public List<Instruction> Instructions { get; set; }
        public List<Course> Subcourses { get; set; }
    }
}
