using Microsoft.EntityFrameworkCore;

namespace AppUtn.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("AppUtnApiContextPostgreSQLExternal") ?? throw new InvalidOperationException("Connection string 'AppUtnApiContext' not found.");

            builder.Services.AddDbContext<AppUtnApiContext>(
                //options => options.UseSqlServer(connectionString)
                options => options.UseNpgsql(connectionString) // Usar PostegreSQL en lugar de SQL Server
                //options => options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
                //options => options.UseOracle(connectionString)
                );

            
            // Add services to the container.

            builder.Services.AddControllers()
                // Para solucionar el problema de referencia circular al serializar objetos con Newtonsoft.Json
                .AddNewtonsoftJson(
                options => options.SerializerSettings.ReferenceLoopHandling = 
                Newtonsoft.Json.ReferenceLoopHandling.Ignore
                );
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            //if (app.Environment.IsDevelopment())
            //{
                app.UseSwagger();
                app.UseSwaggerUI();
            //}

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
