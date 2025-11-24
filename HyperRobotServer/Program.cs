using HyperRobotServer;
using HyperRobotServer.Data;
using HyperRobotServer.Repository;
using HyperRobotServer.Service;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<MapService>();
builder.Services.AddScoped<ProblemService>();
builder.Services.AddScoped<MapRepository>();
builder.Services.AddScoped<ProblemRepository>();
builder.Services.AddScoped<GoalRepository>();
builder.Services.AddScoped<RobotPositionRepository>();
builder.Services.AddScoped<MoveRepository>();
builder.Services.AddScoped<MoveService>();



builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    ));


// CORSの契約
builder.Services.AddCors(options =>
{
options.AddPolicy("AllowAngularApp",
    policy =>

        policy
            .WithOrigins("http://localhost:4200") // AngularデバッグURL
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
        );
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();

//  CORSをルーティングの前で有効化
app.UseCors("AllowAngularApp");
app.UseAuthorization();

app.MapControllers();

app.Run();



