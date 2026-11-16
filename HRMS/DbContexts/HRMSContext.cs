using HRMS.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Runtime.Intrinsics.X86;

namespace HRMS.DbContexts
{
    public class HRMSContext : DbContext
    {
        public HRMSContext(DbContextOptions<HRMSContext> options) : base(options)
        {
            // DbContextOptions (Options) - have & need 👇🏻
            // sql provider : DB type you want to use 
            // connection string ( it will visit the appsettings.jason file)


            // why you but the connectin string in jason file
            // -- because when you deploy your project you can access this file and change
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
                new Lookup { Id = 8, MajorCode = 1, MinorCode = 3, Name = "Techincal" },

                new Lookup { Id = 9, MajorCode = 2, MinorCode = 0, Name = "Vacation Types" },
                new Lookup { Id = 10, MajorCode = 2, MinorCode = 1, Name = "Annual Vacation" },
                new Lookup { Id = 11, MajorCode = 2, MinorCode = 2, Name = "Sick Vacation" },
                new Lookup { Id = 12, MajorCode = 2, MinorCode = 3, Name = "Unpaid Vacation" }
                );


            modelBuilder.Entity<Vacation>().HasData(
                // Annual Vacation
                new Vacation
                {
                    Id = 1,
                    EmployeeId = 1,
                    CreationDate = new DateTime(2026, 11, 16, 10, 0, 0),
                    StartDate = new DateTime(2026, 12, 10, 0, 0, 0),
                    EndDate = new DateTime(2026, 12, 17, 23, 59, 59),
                    TypeId = 10,
                    Notes = null
                },
                // Sick Vacation
                new Vacation
                {
                    Id = 2,
                    EmployeeId = 2,
                    CreationDate = new DateTime(2026, 11, 16, 11, 0, 0),
                    StartDate = new DateTime(2027, 1, 5, 0, 0, 0),
                    EndDate = new DateTime(2027, 1, 7, 23, 59, 59),
                    TypeId = 11,
                    Notes = "Medical leave"
                },
                // Unpaid Vacation
                new Vacation
                {
                    Id = 3,
                    EmployeeId = 2,
                    CreationDate = new DateTime(2026, 11, 16, 12, 0, 0),
                    StartDate = new DateTime(2027, 2, 1, 0, 0, 0),
                    EndDate = new DateTime(2027, 2, 5, 23, 59, 59),
                    TypeId = 12,
                    Notes = "Personal reasons"
                }
                );

            // Seeding PUT you can't seed the hash password BECAUSE ( he just love static values )
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "Admin", HashedPassword = "$2a$11$nLXGYE0cNJU8y6x0vme6w.eUXUTF1NUDxGCc1WyzP4lAzc0kNwBhe", IsAdmin = true }
                );

            // ( HASHING  VS ENCRYPTION )
            //Encryption: I have a secret key when hashing a string, but I can use the same key for encryption.
            //Hashing: no key, and the hashed string can't be converted back to a normal string because it's completely random.
            // EX -> $2a$11$nLXGYE0cNJU8y6x0vme6w.eUXUTF1NUDxGCc1WyzP4lAzc0kNwBhe
            //HashedPassword = BCrypt.Net.BCrypt.HashPassword("Admin@123")



            /* If you don't want to do navigation in employees modle
            modelBuilder.Entity<Employee>()
                .HasOne(x => x.Department) // each employee has one department
                .WithMany() // each department has many employees
                .HasForeignKey(x => x.DepartmentId);
            */

            modelBuilder.Entity<Employee>()
                .HasIndex(x => x.UserId) // -> One To One Relation
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(x => x.Username) // -> One To One Relation
                .IsUnique();

            modelBuilder.Entity<Vacation>()
                .HasOne(x => x.Employee)
                .WithMany()
                .HasForeignKey(x => x.EmployeeId);
        }
        // Tables <--> DbSet
        public DbSet<Employee> Employees { get; set; } // The Name should be save as in DB ++ don't forget to give it the model

        public DbSet<Department> Departments { get; set; }
        public DbSet<Lookup> Lookups { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<Vacation> Vacations { get; set; }
    }
}
