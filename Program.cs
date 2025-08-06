using GestorTareaPersonales.DAL;
using GestorTareaPersonales.Models;
using GestorTareaPersonales.Services;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics; 
using System.Net; 
using Microsoft.AspNetCore.Diagnostics; 

var builder = WebApplication.CreateBuilder(args);


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<ITareasRepository, TareasRepository>();
builder.Services.AddScoped<ITareasServices, TareasServices>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();
}
else
{
    
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

           
            var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
            var exception = exceptionHandlerPathFeature?.Error;

           
            Debug.WriteLine($"Ocurrió un error inesperado: {exception?.Message}");
            Debug.WriteLine($"StackTrace: {exception?.StackTrace}");
           
            var errorMessage = "Ha ocurrido un error inesperado en el servidor. Por favor, inténtalo de nuevo más tarde.";

            await context.Response.WriteAsJsonAsync(new
            {
                StatusCode = context.Response.StatusCode,
                Message = errorMessage
            });
        });
    });
}



app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();