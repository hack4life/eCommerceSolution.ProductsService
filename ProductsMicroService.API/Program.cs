using BusinessLogicLayer;
using DataAccessLayer;
using ProductsMicroService.API.Endpoints;
using ProductsMicroService.API.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDALService(builder.Configuration);
builder.Services.AddBLLServices();
builder.Services.AddCors(opt =>
{
    opt.AddDefaultPolicy(policy =>
    {
        policy
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod();

    });
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

await app.Services.InitializeDatabase<Program>();

// Configure the HTTP request pipeline.


app.UseExceptionHandlingMiddleware();
app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{

    app.UseSwagger();

    app.UseSwaggerUI();
}


app.UseCors();

app.MapProductsEndpoints();



app.Run();

