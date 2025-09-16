using MediatR;
using Modules.Courses.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modules.Courses.Application.Queries
{
    public class GetCourseByIdQuert(int id) : IRequest<Course>
    {
        public int Id { get; } = id;
    }

    public class GetCourseByIdQuertHandler(ICourseRepository repository) : IRequestHandler<GetCourseByIdQuert, Course>
    {
        ICourseRepository m_repository { get; } = repository;
        public async Task<Course> Handle(GetCourseByIdQuert request, CancellationToken cancellationToken)
        {
            return await m_repository.GetByIdAsync(request.Id);
        }
    }

}
