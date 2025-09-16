using MediatR;
using Modules.Courses.Application.Dtos;
using Modules.Courses.Domain;
using Modules.Ingrediences.Domain;
using Modules.Instructions.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modules.Courses.Application.Commands
{
    public record AddCourseCommand(AddCourseDto dto) : IRequest<int>;

    public class AddCourseCommandHandler(ICourseRepository service) : IRequestHandler<AddCourseCommand, int>
    {
        ICourseRepository m_repository { get; } = service;
        public async Task<int> Handle(AddCourseCommand request, CancellationToken cancellationToken)
        {
            var course = request.dto.ToCourse();
            var courseId = await m_repository.AddAsync(course);
            foreach (Instruction instruction in course.Instructions)
            {
                instruction.CourseId = courseId;
                await HandleInstruction(instruction);
            }
            return course.Id;
        }
        private async Task HandleInstruction(Instruction instruction)
        {
            await m_repository.AddInstructionAsync(instruction);
            foreach (Ingredience ingredience in instruction.Ingrediences)
            {
                ingredience.InstructionId = instruction.Id;
                await HandleIngredience(ingredience);
            }
        }
        private async Task HandleIngredience(Ingredience ingredience)
        {
            await m_repository.AddIngredienceAsync(ingredience);
        }
    }
}
