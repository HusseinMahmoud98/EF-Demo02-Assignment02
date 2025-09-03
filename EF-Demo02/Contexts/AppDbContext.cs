using EF_Demo02.Configurations;
using EF_Demo02.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EF_Demo02.Contexts
{
    internal class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = .; Database = Demo02_Rev; Trusted_Connection = True; TrustServerCertificate = True;");
       
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Employee
            //modelBuilder.Entity<Employee>().HasKey(e => e.Id);
            //modelBuilder.Entity<Employee>().Property(e => e.Id)
            //    .UseIdentityColumn(10, 10);

            //modelBuilder.Entity<Employee>().Property(e => e.Name)
            //    .HasColumnType("varchar")
            //    .HasColumnName("EmpName")
            //    .HasMaxLength(50)
            //    .IsRequired();

            modelBuilder.ApplyConfiguration(new EmployeeConfiguraton());
            modelBuilder.ApplyConfiguration(new DepartmentConfiguration());


            //modelBuilder.Entity<Employee>()
            //    .HasOne(e => e.department)
            //    .WithOne(d => d.Manager)
            //    .HasForeignKey<Department>( d=> d.EmpId);

            modelBuilder.Entity<Department>()
                .HasOne(d => d.Manager)
                .WithOne(e => e.department)
                .HasForeignKey<Department>(d => d.EmpId);

            modelBuilder.Entity<Department>()
                .HasMany(d => d.employees)
                .WithOne(e => e.Work_For)
                .HasForeignKey(e => e.WorkForId);


            modelBuilder.Entity<StudentCourse>().HasKey(sc => new { sc.CourseId, sc.StudentId });

            #endregion
            // modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());


        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
    }
}
