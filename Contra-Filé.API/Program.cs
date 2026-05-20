using Contra_Filé.API.Exceptions;
using Contra_Filé.Extensions;

namespace Contra_Filé.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddContraFiléDbContext(builder.Configuration);
        builder.Services.AddContraFiléServices();
        builder.Services.AddContraFiléSwagger();

        builder.Services.AddControllers();

        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddProblemDetails();

        var app = builder.Build();

        // ExceptionHandler ANTES do roteamento
        app.UseExceptionHandler();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Contra-Filé API v1");
                options.RoutePrefix = ""; // Swagger na raiz: http://localhost:5xxx/
            });
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}