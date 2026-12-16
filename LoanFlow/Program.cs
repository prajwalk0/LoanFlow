using LoanFlow.Data;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("loanflow")
    ?? throw new InvalidOperationException("The LoanFlow connection string is missing.");

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<LoanFlowDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.NumberHandling =
        System.Text.Json.Serialization.JsonNumberHandling.Strict;
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "LoanFlow API"));
}



app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();
