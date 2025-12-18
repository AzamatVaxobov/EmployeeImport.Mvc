using EmployeeImport.Mvc.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeImport.Mvc.Data.Configurations
{
    namespace EmployeeApp.Core.Data.Configurations
    {
        public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
        {
            public void Configure(EntityTypeBuilder<Employee> builder)
            {
                builder.ToTable("Employees");

                builder.HasKey(e => e.Id);

                builder.Property(e => e.PayrollNumber)
                       .IsRequired()
                       .HasMaxLength(50);

                builder.Property(e => e.Forenames)
                       .IsRequired()
                       .HasMaxLength(100);

                builder.Property(e => e.Surname)
                       .IsRequired()
                       .HasMaxLength(100);

                builder.Property(e => e.DateOfBirth)
                       .HasColumnType("date");

                builder.Property(e => e.Telephone)
                       .HasMaxLength(50);

                builder.Property(e => e.Mobile)
                       .HasMaxLength(50);

                builder.Property(e => e.Address)
                       .HasMaxLength(200);

                builder.Property(e => e.Address2)
                       .HasMaxLength(200);

                builder.Property(e => e.Postcode)
                       .HasMaxLength(20);

                builder.Property(e => e.EmailHome)
                       .HasMaxLength(100);

                builder.Property(e => e.StartDate)
                       .HasColumnType("date");

                builder.HasIndex(e => e.PayrollNumber).IsUnique();
                builder.HasIndex(e => e.Mobile).IsUnique();
                builder.HasIndex(e => e.EmailHome).IsUnique();
            }
        }
    }
}
