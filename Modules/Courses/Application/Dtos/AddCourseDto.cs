using Modules.Courses.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modules.Courses.Application.Dtos
{
    public class AddCourseDto
    {
        public string Title { get; set; }
        public int DurationInMinutes { get; set; }
        public List<AddInstructionDto> Instructions { get; set; }

        public Course ToCourse()
        {
            return new Course
            {
                Title = this.Title,
                DurationInMinutes = this.DurationInMinutes,
                Instructions = this.Instructions.Select(i => i.ToInstruction()).ToList()
            };
        }
    }
}
