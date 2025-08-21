using Microsoft.AspNetCore.HttpLogging;
using TaskManager.Api.Extensions;
using TaskManager.Application.Extensions;
using TaskManager.Infrastructure.DependencyInjection;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddHttpLogging(opt =>
{
    opt.LoggingFields = HttpLoggingFields.RequestBody | HttpLoggingFields.RequestHeaders |
                        HttpLoggingFields.RequestPath | HttpLoggingFields.ResponseBody |
                        HttpLoggingFields.ResponseHeaders | HttpLoggingFields.Duration;
});

builder.Services.AddApplication();
builder.AddOptions();
builder.Services.AddBearerAuthentication(builder.Configuration);
builder.AddSwagger();
builder.Services.AddInfrastructure(builder.Configuration);


var app = builder.Build();

app.UseHttpLogging();
app.UseAuthentication();
app.UseAuthorization();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.Run();