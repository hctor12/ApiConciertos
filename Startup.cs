using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace ApiConciertos;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    // This method gets called by the runtime. Use this method to add services to the container
    public void ConfigureServices(IServiceCollection services)
    {
        string connectionString = Configuration.GetConnectionString("ConciertosDb") ?? "";
        
        if (string.IsNullOrEmpty(connectionString))
        {
            try
            {
                var client = new Amazon.SecretsManager.AmazonSecretsManagerClient();
                var response = client.GetSecretValueAsync(new Amazon.SecretsManager.Model.GetSecretValueRequest 
                { 
                    SecretId = "DB_Conciertos" 
                }).GetAwaiter().GetResult();
                connectionString = response.SecretString;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error leyendo el secreto de la base de datos: " + ex.Message);
            }
        }
        
        services.AddDbContext<ApiConciertos.Data.ConciertosContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddTransient<ApiConciertos.Repositories.RepositoryConciertos>();

        services.AddControllers();
        services.AddOpenApi();
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapOpenApi();
            endpoints.MapScalarApiReference();
            endpoints.MapGet("/", context =>
            {
                context.Response.Redirect(context.Request.PathBase + "/scalar/v1");
                return Task.CompletedTask;
            });
        });
    }
}