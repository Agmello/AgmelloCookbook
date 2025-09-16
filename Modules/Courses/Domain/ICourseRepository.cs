using Modules.Ingrediences.Domain;
using Modules.Instructions.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modules.Courses.Domain
{
    public interface ICourseRepository
    {
        Task<Course> GetByIdAsync(int id);
        Task<int> AddAsync(Course course);
        Task<int> AddInstructionAsync(Instruction instruction);
        Task AddIngredienceAsync(Ingredience ingredience);
    }
}
