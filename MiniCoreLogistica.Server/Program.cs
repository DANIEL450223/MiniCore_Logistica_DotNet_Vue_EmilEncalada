var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirVue", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<MiniCoreLogistica.Server.Services.LogisticaService>();

var app = builder.Build();

app.UseCors("PermitirVue");

app.UseSwagger();
app.UseSwaggerUI();

// Se comenta para evitar problemas locales entre HTTP y HTTPS.
// app.UseHttpsRedirection();

app.MapControllers();

app.Run();