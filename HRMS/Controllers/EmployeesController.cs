using HRMS.DbContexts;
using HRMS.DTOs.EmployeeDto;
using HRMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Security.Claims;

namespace HRMS.Controllers
{
    //Data Annotations => Class , Methods , Properties , Parameters 
    [Authorize] // have token
    [Route("api/[controller]")] // or [controller] or Employees -> api /Employees ( ways how get to the class )
    [ApiController] // this telling the .NET its not normal class it's api controller 
    public class EmployeesController : ControllerBase
    {
        // CRUD Operations
        // C : Create
        // R : Read
        // U : Update
        // D : Delete

        // dependency injection -> ready to use objects
        // use (readonly) rather than (const) && there is why (readonly)
        private readonly HRMSContext _dbContext; // = new HRMSContext();

        // we get the ready object from the constructor and but it in our _dbContext 
        // by using the ( Container ) you add it in Program.cs file
        public EmployeesController(HRMSContext dbContext)
        {
            _dbContext = dbContext;
        }

        /*
        // Mock Data -- Not in the DataBase
        public static List<Employee> employees = new List<Employee>
        {
            new Employee {Id = 1 , FirstName = "Ahmad" , LastName = "Yazeed" , Email = "Shmaylhe@gmail.com",
                Position = "Developer" , BirthDate = new DateTime(2004 , 11 , 11) , PhoneNumber = "+0795722986" ,
                IsActive = true , StartDate =DateTime.Now , Salary = 1000},

            new Employee(){ Id = 2, FirstName = "Layla", LastName = "Kareem", Email = "Layla@123.com",
                Position = "HR", BirthDate = new DateTime(2000,1,25), PhoneNumber = "+9625588625",
                IsActive = true, StartDate = new DateTime(2026, 1, 1), Salary = 1000},

            new Employee(){ Id = 3, FirstName = "Yousef", LastName = "Faris", Email = "Yousef@123.com",
                Position = "Manager", BirthDate = new DateTime(1996,1,25), PhoneNumber = "+9625588625",
                IsActive = true, StartDate = new DateTime(2026, 1, 1), Salary = 1200},

            new Employee(){ Id = 4, FirstName = "Nadia", LastName = "Zaid", Email = "Nadia@123.com",
                Position = "Developer", BirthDate = new DateTime(1999,1,25), PhoneNumber = "+9625588625",
                IsActive = true, StartDate = new DateTime(2026, 1, 1), Salary = 800}

        };
        */

        // IEnumerable vs IQueryable ( is importan for data Filtering)
        // IEnumerable -> The data is inside the .NET
        // IQueryable -> The LNQ will be handled by the Entity Framework and put inside the database.
        // database first vs code first approach
        //[Authorize(Roles = "HR,Admin")] // have token
        [HttpGet] // No Way Have [FromBody]

        public IActionResult GetByCriteria([FromQuery] SearchEmployeeDto searchEmployeeDto) // (?) i will filtter by position if you want
        {
            try
            {
                // using Object With Method to ( Extract From Token )
                var role = User.FindFirst(ClaimTypes.Role)?.Value;
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                //why don't use .ToList() -> it will take the data from DB and make a List in .NET
                var data = from emp in _dbContext.Employees//.ToList() -> switch to IEnumerable
                           from dep in _dbContext.Departments.Where(x => x.Id == emp.DepartmentId).DefaultIfEmpty() // inner join + DefaultIfEmpty() -> left join
                           from man in _dbContext.Employees.Where(x => x.Id == emp.ManagerId).DefaultIfEmpty()
                           from lookup in _dbContext.Lookups.Where(x => x.Id == emp.PositionId).DefaultIfEmpty()
                           where (searchEmployeeDto.PoistionId == null || emp.PositionId == searchEmployeeDto.PoistionId) &&
                                 (searchEmployeeDto.Name == null || emp.FirstName.ToUpper().Contains(searchEmployeeDto.Name.ToUpper())) &&
                                 (searchEmployeeDto.IsActive == null || emp.IsActive == searchEmployeeDto.IsActive)
                           orderby emp.Id descending
                           select new EmployeeDto
                           {
                               Id = emp.Id,
                               FullName = emp.FirstName + " " + emp.LastName,
                               PositionId = emp.PositionId,
                               PositionName = lookup.Name, // Nav ?
                               BirthDate = emp.BirthDate,
                               StartDate = emp.StartDate,
                               EndDate = emp.EndDate,
                               Salary = emp.Salary,
                               DepartmentId = emp.DepartmentId,
                               DepartmentName = dep.Name,
                               ManagerId = man.Id,
                               ManagerName = emp.FirstName + " " + emp.LastName,

                               UserId = emp.UserId // here
                           };

                if(role?.ToUpper()  != "ADMIN" && role?.ToUpper() != "HR")
                {
                    data = data.Where(x => x.UserId == long.Parse(userId));
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Exception("An unexpected error occurred"));
            }

        }



        [HttpGet("{id:long}")] // Route Parameter -> value part of url

        public IActionResult GetById(long id)
        {
            try
            {
                // you can use include here
                var data = _dbContext.Employees.Select(x => new EmployeeDto //This is called Projection.
                {
                    Id = x.Id,
                    FullName = x.FirstName + " " + x.LastName,
                    PositionId = x.PositionId,
                    PositionName = x.Lookups.Name, // Navigation 
                    BirthDate = x.BirthDate,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    Salary = x.Salary,
                    DepartmentId = x.DepartmentId,
                    DepartmentName = x.Department.Name, // same as include ( but diract not all of them)
                    ManagerId = x.ManagerId,
                    ManagerName = x.Manager.FirstName + " " + x.Manager.LastName
                }).FirstOrDefault(x => x.Id == id);

                //                              take alse the navigation 
                //var data = _dbContext.Employees.Include(x => x.Department).Include(x => x.Manager).FirstOrDefault(e => e.Id == id);
                if (data == null)
                {
                    return NotFound(new Exception("Employee Not Found!"));
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Exception("An unexpected error occurred"));
            }

        }
        // -> whys to navigations
        // Eager Loading => Include(x => x.Department)
        // Projection => Select With Navigations
        // Layze Loding 

        [Authorize(Roles = "HR,Admin")] // have token
        [HttpPost] // To Add

        public IActionResult Create([FromBody] SaveEmployeeDto employeeDto)
        {

            try
            {
                if (employeeDto.EndDate != null && employeeDto.EndDate < employeeDto.StartDate)
                {
                    return BadRequest(new Exception("End Date cannot be earlier than Start Date"));
                }

                var user = new User()
                {
                    Id = 0,
                    Username = $"{employeeDto.FirstName}_{employeeDto.LastName}_HRMS",
                    HashedPassword = BCrypt.Net.BCrypt.HashPassword($"{employeeDto.FirstName}@123"),
                    IsAdmin = false
                };

                var existUser = _dbContext.Users.Any(x => x.Username.ToUpper() == user.Username.ToUpper());
                if (existUser)
                {
                    return BadRequest(new Exception("Cannot Add Employee : Username Already Exist"));
                }
                _dbContext.Users.Add(user); // adding the use before the employee ( the id will fill aotu because of Navigation )


                var employee = new Employee
                {
                    // the Id no need here because you connected to the DB ( deualte 0)
                    //Id = (employees.LastOrDefault()?.Id ?? 0) + 1, // To avoid the Object Refrence Error 
                    Id = 0,
                    FirstName = employeeDto.FirstName,
                    LastName = employeeDto.LastName,
                    PositionId = employeeDto.PositionId,
                    BirthDate = employeeDto.BirthDate.Value, //.Value can throw an exception when the property is null.
                    StartDate = employeeDto.StartDate.Value, //.Value can throw an exception when the property is null.
                    EndDate = employeeDto.EndDate,
                    Email = employeeDto.Email,
                    IsActive = employeeDto.IsActive,
                    PhoneNumber = employeeDto.PhoneNumber,
                    Salary = employeeDto.Salary,
                    DepartmentId = employeeDto.DepartmentId,
                    ManagerId = employeeDto.ManagerId,

                    //UserId = user.Id  // no need ❌
                    User = user // Navigation ( link User with Employee )
                };

                _dbContext.Employees.Add(employee);
                _dbContext.SaveChanges(); // just do it  // really importain i should understand it better // i have to be done one time
                return Ok(employee.Id);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Exception("An unexpected error occurred"));
            }

        }

        [Authorize(Roles = "HR,Admin")] // have token
        [HttpPut("{id:long}")] // To Update
        // [HttpPatch] // Same meaning ( Put on one proprity )
        public IActionResult Update([FromRoute] long id, [FromBody] SaveEmployeeDto employeeDto)
        {
            try
            {
                if (id != employeeDto.Id) //This ensures that the ID in the URL matches the ID in the request body.
                {
                    return BadRequest(new Exception("Id Mismatch"));
                }


                //Why don't we use -> _dbContext.Employees.Update(employeeDto)? 👇🏻
                var employee = _dbContext.Employees.FirstOrDefault(f => f.Id == employeeDto.Id);
                //EF Core detects the changes and generates the appropriate SQL UPDATE statement.



                if (employee == null)
                {
                    return NotFound(new Exception("Employee Dose Not Exist"));
                }

                if (employeeDto.EndDate != null && employeeDto.EndDate < employeeDto.StartDate)
                {
                    return BadRequest(new Exception("End Date cannot be earlier than Start Date"));
                }

                employee.FirstName = employeeDto.FirstName;
                employee.LastName = employeeDto.LastName;
                employee.PositionId = employeeDto.PositionId;
                employee.BirthDate = employeeDto.BirthDate.Value;
                employee.StartDate = employeeDto.StartDate.Value;
                employee.EndDate = employeeDto.EndDate;
                employee.Email = employeeDto.Email;
                employee.IsActive = employeeDto.IsActive;
                employee.Salary = employeeDto.Salary;
                employee.PhoneNumber = employeeDto.PhoneNumber;
                employee.DepartmentId = employeeDto.DepartmentId;
                employee.ManagerId = employeeDto.ManagerId;

                _dbContext.SaveChanges();
                return Ok(employee.Id);
            }
            // IF is not expected
            //catch (NullReferenceException)
            //{
            //    return NotFound(new Exception("Employee does not Exist"));
            //}
            catch (Exception ex)
            {
                return StatusCode(500, new Exception("An unexpected error occurred"));
            }


        }
        [Authorize(Roles = "HR,Admin")] // have token
        [HttpDelete("{id:long}")]
        public IActionResult Delete(long id)
        {

            try
            {
                var employee = _dbContext.Employees.FirstOrDefault(f => f.Id == id);

                if (employee == null)
                {
                    return NotFound(new Exception("Employee Dose Not Exist"));
                }

                _dbContext.Employees.Remove(employee);
                _dbContext.SaveChanges();
                return Ok();
            }



            catch (Exception ex)
            {
                return StatusCode(500, new Exception("An unexpected error occurred"));
            }
        }


        #region Learn EndPoint
        /*

        [HttpGet] // determine the type of end point -- Get {{HRMS_HostAddress}}/api/Employees
        public IActionResult GetEmployees() // End Point (method)
        {
            return Ok(new { Id = 1, Name = "Ahmad" }); // Status 200

            
           // return NotFound("Employee Not Found"); // Statuse 404
           // return BadRequest("Request Error"); // Statuse 400 
           // return StatusCode(500, "Internal Server Error"); // Statuse 500
            


        }

        
        [HttpGet("employees")]//  Get {{HRMS_HostAddress}}/api/Employees/employees

        public IActionResult Employees()
        {
            return Ok(new {Id = 2 , Name = "Omar"});
        }

        */
        #endregion
    }


    // Swagger && URL 
    // Request Body | Query Parameter
    // Simple Type  = string , int , double .... // Query Parameter by default ++ Apper in URL
    // Complex Type = Dto , Object ... // Body by default

    // Can have multiple Query Parameters
    // Can only have one Request Body 

    // Get endpoints cannot have body


    // There is a differance between Route Parameter and Queray Parameter in the URL
}
