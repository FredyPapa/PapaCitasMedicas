using Papa.CitasMedicas.API.Middelware;
using Papa.CitasMedicas.Application;
using Papa.CitasMedicas.Infraestructure;
using Papa.CitasMedicas.Infraestructure.Configurations.Authentication.Extensions;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services
    .AddApplication()
    .AddInfraestructure(builder.Configuration)
    .AddAuthenticationConfig(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();

