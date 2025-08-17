using Microsoft.EntityFrameworkCore;
using TaskTracker.API.Data;
using System;
using TaskTracker.API.Services;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using TaskTracker.API.Repositories;
using Microsoft.OpenApi.Models;
using FluentValidation;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);



// Авторизация в SWAGGER
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "TaskTracker API", Version = "v1" });

    // 🔐 Настройка JWT авторизации
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Введите токен в формате: Bearer {your token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddControllers();

// Добавление валидации
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();


builder.Services.AddControllers(); // Добавляем контроллеры
builder.Services.AddEndpointsApiExplorer(); // Для Swagger
builder.Services.AddSwaggerGen(); // Подключаем Swagger
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=tasktracker.db"));

builder.Services.AddScoped<IAuthService, AuthService>(); // Регистрируем сервис авторизации
builder.Services.AddScoped<ITaskService, TaskService>(); // Регистрируем сервис Задач
builder.Services.AddScoped<ITaskRepository, TaskRepository>(); // Регистрируем сервис Репозитория

builder.Services.AddAutoMapper(typeof(Program)); //Регистрация Автомаппера 


var key = Encoding.ASCII.GetBytes("sdfkjdjfgkdfg_wsfklgdglk$skfgjksdlgjsdfgklfdgjdfgjdfdfg");

builder.Services.AddAuthentication(opt =>
{
    opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(opt =>
{
    opt.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers(); // Подключаем контроллеры

app.Run();
