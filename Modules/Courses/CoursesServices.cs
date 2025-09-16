using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modules.Courses
{
    public class CoursesServices
    {
        IServiceCollection m_services;
        public CoursesServices(IServiceCollection services)
        {
            m_services = services;
        }

        public void Setup(IServiceCollection services)
        {
        }
    }
}
