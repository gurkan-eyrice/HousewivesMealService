using Hangfire;
using MamaBites_Api.Hubs;
using MamaBites_Api.Models.DapperContext;
using MamaBites_Api.Repositories.AboutPageAboutUsRepository;
using MamaBites_Api.Repositories.AboutPageSubFeatureRepository;
using MamaBites_Api.Repositories.AboutPageTotalNumbersRepository;
using MamaBites_Api.Repositories.AboutPageWhyUsRepository;
using MamaBites_Api.Repositories.AboutPageWhyUsSubFeatureRepository;
using MamaBites_Api.Repositories.AmenitiesSubRepository;
using MamaBites_Api.Repositories.DashBoardRepository;
using MamaBites_Api.Repositories.DocumentsRepository;
using MamaBites_Api.Repositories.FooterRepository;
using MamaBites_Api.Repositories.GetLocationRepository;
using MamaBites_Api.Repositories.LoginRepository;
using MamaBites_Api.Repositories.LogoRepository;
using MamaBites_Api.Repositories.MealRepository;
using MamaBites_Api.Repositories.MessageRepository;
using MamaBites_Api.Repositories.OrderRepository;
using MamaBites_Api.Repositories.PMealRepository;
using MamaBites_Api.Repositories.PSalerRepository;
using MamaBites_Api.Repositories.PSingleAmenitiesRepository;
using MamaBites_Api.Repositories.PSingleImgRepository;
using MamaBites_Api.Repositories.PSingleRepository;
using MamaBites_Api.Repositories.ServiceRepository;
using MamaBites_Api.Repositories.TestimonialPartRepository;
using MamaBites_Api.Repositories.TestimonialRepository;
using MamaBites_Api.Repositories.TitleRepository;
using MamaBites_Api.Repositories.ToDoListRepository;
using MamaBites_Api.Repositories.UserRepository;
using MamaBites_Api.Repositories.WhoWeAreRepository;
using MamaBites_Api.Tools;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

// CORS yapýlandýrmasýný ekleyin
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost", builder =>
    {
        builder.WithOrigins("https://localhost:7042") // Frontend uygulamanýzýn URL'si
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

// Add services to the container.

builder.Services.AddTransient<Context>();
builder.Services.AddTransient<IPMealRepository, PMealRepository>();
builder.Services.AddTransient<ITitleRepository, TitleRepository>();
builder.Services.AddTransient<IWhoWeAreRepository, WhoWeAreRepository>();
builder.Services.AddTransient<IServiceRepository, ServiceRepository>();
builder.Services.AddTransient<IPSalerRepository, PSalerRepository>();
builder.Services.AddTransient<ITestimonialPartRepository, TestimonialPartRepository>();
builder.Services.AddTransient<ITestimonialRepository, TestimonialRepository>();
builder.Services.AddTransient<ILogoRepository, LogoRepository>();
builder.Services.AddTransient<IAboutPageAboutUsRepository, AboutPageAboutUsRepository>();
builder.Services.AddTransient<IAboutPageSubFeatureRepository, AboutPageSubFeatureRepository>();
builder.Services.AddTransient<IAboutPageWhyUsRepository, AboutPageWhyUsRepository>();
builder.Services.AddTransient<IAboutPageWhyUsSubFeatureRepository, AboutPageWhyUsSubFeatureRepository>();
builder.Services.AddTransient<IAboutPageTotalNumbersRepository, AboutPageTotalNumbersRepository>();
builder.Services.AddTransient<IFooterRepository, FooterRepository>();
builder.Services.AddTransient<IMealRepository, MealRepository>();
builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddTransient<IPSingleRepository, PSingleRepository>();
builder.Services.AddTransient<IPSingleImgRepository, PSingleImgRepository>();
builder.Services.AddTransient<IPSingleAmenitiesRepository, PSingleAmenitiesRepository>();
builder.Services.AddTransient<IAmenitiesSubRepository, AmenitiesSubRepository>();
builder.Services.AddTransient<IGetLocationRepository, GetLocationRepository>();
builder.Services.AddTransient<IMessageRepository, MessageRepository>();
builder.Services.AddTransient<IOrderRepository, OrderRepository>();
builder.Services.AddTransient<IDocumentsRepository, DocumentsRepository>();
builder.Services.AddTransient<IDashBoardRepository, DashBoardRepository>();
builder.Services.AddTransient<IToDoListRepository, ToDoListRepository>();

builder.Services.AddTransient<RequestTimeoutService>();

builder.Services.AddHangfire(config =>
{
    config.UseSqlServerStorage(builder.Configuration.GetConnectionString("connection"));
});
builder.Services.AddHangfireServer();



builder.Services.AddCors(opt =>
{
    opt.AddPolicy("CorsPolicy", builder =>
    {
        builder.AllowAnyHeader()
               .AllowAnyMethod()
               .SetIsOriginAllowed((host) => true)
               .AllowCredentials();
    });
});
builder.Services.AddSignalR();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHangfireDashboard("/hangfire");

app.UseCors("CorsPolicy");

// CORS'u kullan
app.UseCors("AllowLocalhost");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapHub<SignalRHub>("/signalrhub");

app.Run();
