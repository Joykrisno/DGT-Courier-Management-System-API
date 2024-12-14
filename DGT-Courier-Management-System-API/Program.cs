using DGT_Courier_Management_System_API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<UserService>(); // Service registration
builder.Services.AddScoped<ParcelService>();

// Add services to the container.
builder.Services.AddSingleton<DatabaseHelper>();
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

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
