
using Microsoft.EntityFrameworkCore;
using ThanhNgaDerma_API.Middleware;
using ThanhNgaDerma_Application.Common.Interfaces;
using ThanhNgaDerma_Application.DependencyInjection;
using ThanhNgaDerma_Application.Features.Roles.Rules;
using ThanhNgaDerma_Infrastructure.DependencyInjection;
using ThanhNgaDerma_Infrastructure.Persistence;


namespace ThanhNgaDerma_API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddApplication();

            builder.Services.AddInfrastructure(builder.Configuration);



            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddScoped<RoleBusinessRules>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseMiddleware<ExceptionHandlingMiddleware>();
            app.UseAuthorization();

            
            app.MapControllers();


            // ===========================
            // Kiểm tra kết nối PostgreSQL
            // ===========================
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                if (db.Database.CanConnect())
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("=================================");
                    Console.WriteLine(" PostgreSQL Connected Successfully");
                    Console.WriteLine("=================================");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Connection Failed");
                    Console.ResetColor();
                }
            }


            app.Run();
        }
    }
}
