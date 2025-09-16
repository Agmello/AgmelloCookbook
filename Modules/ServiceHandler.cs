using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modules
{
    public class ServiceHandler
    {
        IServiceCollection m_services;
        public ServiceHandler(IServiceCollection services)
        {
            m_services = services;
        }
        public void Setups()
        {
            Courses.CoursesServices coursesServices = new Courses.CoursesServices(m_services);
            coursesServices.Setup(m_services);
        }
    }

}
