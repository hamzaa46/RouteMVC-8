using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data.Configuration
{
    public class BaseConfigration<T> : IEntityTypeConfiguration<T> where T:Base
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {

            builder.Property(d => d.CreatedOn)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(d => d.ModifiedOn)
                   .HasDefaultValueSql("GETDATE()");
        }
    }
}
