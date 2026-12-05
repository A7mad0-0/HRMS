
using HRMS.DbContexts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace HRMS
{
  public class Program
  {
    public static void Main(string[] args)
    {
      var builder = WebApplication.CreateBuilder(args);

      // Add services to the container.

      builder.Services.AddControllers();
      // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
      builder.Services.AddOpenApi();

      builder.Services.AddEndpointsApiExplorer();
      builder.Services.AddSwaggerGen();


      // Token Configuration ( Validating JWT Tokens )
      builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
      .AddJwtBearer(options =>
      {
        var key = Encoding.UTF8.GetBytes("WHAFWEI#!@S!!112312WQEQW@RWQEQW432"); // Define the secret key
        options.TokenValidationParameters = new TokenValidationParameters
        {
          ValidateIssuer = false, // The Source Where The Token Is Issued
          ValidateAudience = false, // The Users Whome Can Use This Token
          ValidateIssuerSigningKey = true, // Make Sure That The Token Is Using My Secret Key
          IssuerSigningKey = new SymmetricSecurityKey(key), // Generate The Token Using Our Key
        };
      });

      // CORS Configuration
      builder.Services.AddCors(options =>
      {
        options.AddPolicy("AllowAngular", builder => // "anyName"
        {
          //builder.AllowAnyOrigin() // allow any websites (bad)
          builder.WithOrigins("http://localhost:4200")//your angular (ng s)
          .AllowAnyHeader()// allow only some (requests) 
          .AllowAnyMethod();
        });
      });
      // Container : Dependency Injection (DI)
      // these infos will deleverd to the ( HRMSContext.cs - to the Constructor )
      builder.Services.AddDbContext<HRMSContext>(options =>
      options.UseSqlServer(builder.Configuration.GetConnectionString("HRMSContext"))
      );


      var app = builder.Build();

      // Configure the HTTP request pipeline.
      if (app.Environment.IsDevelopment())
      {
        app.MapOpenApi();
        app.UseSwagger();
        app.UseSwaggerUI();
      }


      // Middlewares pipe ( Methodes will work in order when start the program )
      app.UseHttpsRedirection();

      app.UseCors("AllowAngular");

      app.UseAuthentication();
      app.UseAuthorization();


      app.MapControllers(); // First Method To Start 

      app.Run();
    }
  }
}
