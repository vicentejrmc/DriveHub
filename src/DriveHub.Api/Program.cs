using DriveHub.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
{ 
    Title = "DriveHub.Api", Version = "v1" 
}));

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("v1/swagger.json", "DriveHub.Api v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthentication(); // Quem é o usuario?
app.UseAuthorization();  //O que ele pode fazer?

app.MapControllers(); //Execultar as rotas definidas dentro das classes marcadas [ApiController]

app.Run();