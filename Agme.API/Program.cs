using Agme.Infrastructure;
using Scalar.AspNetCore;

namespace Agme.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddInfrastructure(builder.Configuration);

            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();
             
            app.UseAuthorization();

            app.MapControllers();
            app.MapOpenApi();              // serves /openapi/v1.json
            app.MapScalarApiReference();   // serves /scalar/v1

            app.Run();
        }
    }
}
