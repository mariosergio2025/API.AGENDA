using Agenda.DBContext;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Agenda
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder();
            builder.Services.AddControllers();
            builder.Services.AddDbContext<AppDbContext>();
            var app = builder.Build();
            

            app.MapControllers(); // Mapeando controler
            app.Run();  // Roda o aplicativo
        }
    }
}
