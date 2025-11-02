using ProductsMicroService.API.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.



var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseExceptionHandlingMiddleware();
app.UseHttpsRedirection();




app.Run();

