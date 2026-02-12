using PortafolioPideky.Model;
using PortafolioPideky.Services;
using PortafolioPideky.Services.IServices;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Error()
    .WriteTo.File("Log/app_.txt", rollingInterval: RollingInterval.Day,
    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:}{NewLine}{Exception}")
    .CreateLogger();

builder.Logging.ClearProviders();
builder.Logging.AddSerilog();
builder.Services.AddHttpClient();

builder.Services.Configure<ConnectionStrings>(builder.Configuration.GetSection("ConnectionStrings"));
builder.Services.Configure<Settings>(builder.Configuration.GetSection("Values"));
builder.Services.AddScoped<IClientFile, ClientFile>();
builder.Services.AddScoped<IPIMProduct, PIMProduct>();
builder.Services.AddScoped<ISqlFactoryRepository, SqlFactoryRepository>();
builder.Services.AddScoped<IClientsPideky, ClientsPideky>();
builder.Services.AddScoped<INotification, Notification>();
builder.Services.AddScoped<ISendFile, SendFile>();
builder.Services.AddScoped<ILogServices, LogServices>();
builder.Services.AddScoped<IServer, Server>();
builder.Services.AddScoped<IDisk, Disk>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
