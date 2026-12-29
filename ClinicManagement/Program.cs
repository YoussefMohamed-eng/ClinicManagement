
using ClinicManagement.Contexts;
using ClinicManagement.Profiles;
using ClinicManagement.Repositories.Classes;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Classes;
using ClinicManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            /*
             * Object creation from controller [controller activation]
             * model binding
             * model validation
             * formatting http response
             */

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            //builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();
            /*
             * register swagger generator
             * generator openApi Json doc describing the APIs
             */
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<ClinicDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();

            var app = builder.Build();

            await app.MigrateAndSeedAsync();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                // create an endpoint that expose the api doc as json
                //http://localhost:5098/api/openapi/v1.json
                //app.MapOpenApi();
                //app.MapOpenApi("openapi/v2.json")


                //middleware making the generated doc accessible over http
                // http://localhost:5098/swagger/v1/swagger.json
                app.UseSwagger();

                // middleware explore and test the APIs from The GUI
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            //Map controller Actions as endpoints
           //allow incoming request to reach the correct controller endpoint
          //based on route attribute [Route] , [Httpget],[Httppost]
            app.MapControllers();

            app.Run();
        }
    }
}
