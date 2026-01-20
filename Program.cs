using ContentModeratorAPI.Data;
using ContentModeratorAPI.Repositories;
using ContentModeratorAPI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.StackExchangeRedis;



var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//register repositotry
builder.Services.AddScoped<IModerationLogRepository, ModerationLogRepository>();

// Register DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// HttpClient for GPT
var apiKey = builder.Configuration["OpenAI:ApiKey"];

builder.Services.AddHttpClient<IGptModerationService, GptModerationService>(client =>
{
	client.BaseAddress = new Uri("https://api.openai.com/");
	client.DefaultRequestHeaders.Add("Authorization", $"Bearer {builder.Configuration["OpenAI:ApiKey"]}");
	client.DefaultRequestHeaders.Add("OpenAI-Beta", "moderations-omni=true");

});
// Redis Cache (optional)
builder.Services.AddStackExchangeRedisCache(options =>
{
	options.Configuration = "localhost:6379";
});




var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();             