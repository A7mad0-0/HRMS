using HRMS.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace HRMS.DbContexts
{
    public class HRMSContext : DbContext
    {
        public HRMSContext(DbContextOptions<HRMSContext> options) : base(options)
        {
            // options
            // sql provider : DB type you want to use 
            // connection string 
        }

        // For Seeding OR For Navigations
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            base.OnModelCreating(modelBuilder);

            // Seeding
            modelBuilder.Entity<Lookup>().HasData( // Filling by object

                // Employee Positions
                new Lookup { Id = 1, MajorCode = 0, MinorCode = 0, Name = "Employee Positions" },
                new Lookup { Id = 2, MajorCode = 0, MinorCode = 1, Name = "HR" },
                new Lookup { Id = 3, MajorCode = 0, MinorCode = 2, Name = "Manager" },
                new Lookup { Id = 4, MajorCode = 0, MinorCode = 3, Name = "Developer" },


                // Department Types
                new Lookup { Id = 5, MajorCode = 1, MinorCode = 0, Name = "Department Types" },
                new Lookup { Id = 6, MajorCode = 1, MinorCode = 1, Name = "Finance" },
                new Lookup { Id = 7, MajorCode = 1, MinorCode = 2, Name = "Adminstrative" },
                new Lookup { Id = 8, MajorCode = 1, MinorCode = 3, Name = "Techincal" }


                );


            /*
            modelBuilder.Entity<Employee>()
                .HasOne(x => x.Department) // each employee has one department
                .WithMany() // each department has many employees
                .HasForeignKey(x => x.DepartmentId);
            */


        }
        // Tables <--> DbSet
        public DbSet<Employee> Employees { get; set; } // The Name should be save as in DB ++ don't forget to give it the model

        public DbSet<Department> Departments { get; set; }
        public DbSet<Lookup> Lookups { get; set; }
    }
}
