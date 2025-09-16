using MediatR;
using Microsoft.AspNetCore.Mvc;
using Modules.Courses.Application.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modules.Courses.API
{

    [ApiController]
    [Route("api/controller")]
    internal class CoursesController : ControllerBase
    {
        private readonly IMediator m_mediator;
        public CoursesController(IMediator mediator)
        {
            m_mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Get(int id)
        {
            m_mediator.Send(new GetCourseByIdQuert(id));
            return Ok("Courses API is working!");
        }
    }
}
