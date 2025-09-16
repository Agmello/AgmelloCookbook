using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Installation
{
    internal abstract class ContextBase<T> where T : class
    {
        public abstract string TableName { get; }
        public void Table(ModelBuilder builder)
        {
            // Define table configurations here if needed
            builder.Entity<T>().ToTable(TableName);
        }
        public virtual void Relationships(ModelBuilder builder)
        {
            // Define relationships here if needed
        }

    }
}
