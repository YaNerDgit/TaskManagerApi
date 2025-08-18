using TaskManager.Api.Extensions;
using TaskManager.Infrastructure.DependencyInjection;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();  
builder.Services.AddEndpointsApiExplorer();

builder.AddOptions();
builder.Services.AddBearerAuthentication(builder.Configuration);
builder.AddSwagger();
builder.Services.AddInfrastructure(builder.Configuration);





var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.Run();
