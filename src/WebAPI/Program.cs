using System;
using Application.Common.Events;
using Application.Common.Interfaces;
using Application.EventHandlers;
using Application.Interfaces;
using Application.Mappings;
using Application.Services;
using Application.Validators;
using AutoMapper;
using Domain.Entities;
using Domain.Events;
using Domain.Interfaces;
using Domain.Services;
using Enyim.Caching.Configuration;
using FluentValidation;
using FluentValidation.AspNetCore;
using Infrastructure.Data;
using Infrastructure.Events;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// FluentValidation - автоматична валідація для всіх контролерів (новий API)
builder.Services.AddFluentValidationAutoValidation(config =>
{
    config.DisableDataAnnotationsValidation = true;
})
.AddFluentValidationClientsideAdapters();

// Реєстрація всіх валідаторів з Application layer
builder.Services.AddValidatorsFromAssemblyContaining<CreateBookDtoValidator>();

// Додаткова конфігурація валідації
ValidatorOptions.Global.DefaultRuleLevelCascadeMode = CascadeMode.Stop;

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Library Management API",
        Version = "v1",
        Description = "API для управління бібліотекою з повною валідацією вхідних даних через FluentValidation"
    });
});

// AutoMapper - реєстрація профілів (AutoMapper 15+)
builder.Services.AddAutoMapper(config =>
{
    config.AddProfile(new MappingProfile());
});

// Memcached - розподілене кешування (замість In-Memory)
builder.Services.AddEnyimMemcached(builder.Configuration);

builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseInMemoryDatabase("LibraryDb"));

// ============================================
// SINGLETON - Один екземпляр на весь час роботи додатку
// ============================================
// Custom Logger - створюється один раз при старті
builder.Services.AddSingleton<ICustomLogger, ConsoleLogger>();

// ============================================
// UNIT OF WORK (SCOPED) - Координація репозиторіїв
// ============================================
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ============================================
// SCOPED - Один екземпляр на HTTP-запит
// ============================================
// Repositories - працюють з DbContext, тому мають бути Scoped
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<ILoanRepository, LoanRepository>();

// Application Services - залежать від репозиторіїв, тому також Scoped
builder.Services.AddScoped<BookService>();
builder.Services.AddScoped<AuthorService>();
builder.Services.AddScoped<MemberService>();
builder.Services.AddScoped<LoanService>();

// BookLoanService - демонструє використання Unit of Work
builder.Services.AddScoped<BookLoanService>();

// Event dispatcher + handlers + notifications - також Scoped
builder.Services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
builder.Services.AddScoped<INotificationService, ConsoleNotificationService>();
builder.Services.AddScoped<IDomainEventHandler<BookLoanedEvent>, BookLoanedEventHandler>();
builder.Services.AddScoped<IDomainEventHandler<BookReturnedEvent>, BookReturnedEventHandler>();

// ============================================
// TRANSIENT - Новий екземпляр при кожному запиті
// ============================================
// Domain Services - легковажна бізнес-логіка без стану
builder.Services.AddTransient<LoanDomainService>();

var app = builder.Build();

// Map domain validation exceptions to 400 Bad Request
app.Use(async (ctx, next) =>
{
    try
    {
        await next();
    }
    catch (ArgumentException ex)
    {
        ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
        await ctx.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
        ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
        await ctx.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
});

// Runtime seeding
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<LibraryContext>();
    context.Database.EnsureCreated();

    if (!await context.Authors.AnyAsync())
    {
        var taras = Author.Create("Тарас", "Шевченко", new DateTime(1814, 3, 9), "Український поет");
        var lesya = Author.Create("Леся", "Українка", new DateTime(1871, 2, 25), "Українська письменниця");
        context.Authors.AddRange(taras, lesya);
        await context.SaveChangesAsync();

        var kobzar = Book.Create("Кобзар", taras.Id, "978-966-03-4721-5", 1840, "Поезія", 5);
        var lisova = Book.Create("Лісова пісня", lesya.Id, "978-966-03-5822-8", 1911, "Драма", 3);
        context.Books.AddRange(kobzar, lisova);

        var ivan = Member.Create("Іван", "Петренко", "ivan@example.com", "+380501234567");
        context.Members.Add(ivan);

        await context.SaveChangesAsync();
    }
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();
app.MapControllers();

// Логування старту додатку за допомогою Singleton сервісу
var logger = app.Services.GetRequiredService<ICustomLogger>();
logger.Log("🚀 Додаток Library Management запущено успішно!");
logger.Log($"📚 Використовується In-Memory Database");
logger.Log($"🔧 DI контейнер налаштовано: Singleton, Scoped, Transient");
logger.Log("✅ FluentValidation: Увімкнено автоматичну валідацію для всіх DTO");
logger.Log("✅ Memcached: Увімкнено розподілене кешування для оптимізації запитів");

app.Run();
