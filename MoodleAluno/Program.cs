using MoodleAluno.Interfaces;
using MoodleAluno.Repositories;
using MoodleAluno.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- INJEÇÃO DE DEPENDÊNCIA CORRETA ---
// O segredo do desacoplamento: dependa da Interface, não da classe!
builder.Services.AddScoped<IEstudanteRepository, EstudanteMemoriaRepository>();
builder.Services.AddScoped<EstudanteService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();