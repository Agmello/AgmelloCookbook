using Microsoft.EntityFrameworkCore;

namespace Installation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var app = new DbHandler();
            app.Database.Migrate();
        }
    }
}
