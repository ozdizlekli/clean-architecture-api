using System;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Persistence.Configurations
{
    public sealed class CarConfiguration : IEntityTypeConfiguration<Domain.Entities.Car>
    {
        

        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Domain.Entities.Car> builder)
        {
            builder.ToTable("Cars");
            builder.HasKey(p => p.Id);
        }
    }
}
