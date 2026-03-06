using MoodleAluno.Entities;
using MoodleAluno.Interfaces;

namespace MoodleAluno.Repositories;

public class EstudanteMemoriaRepository : IEstudanteRepository
{
    private static readonly List<Estudante> _lista = new()
    {
        new Estudante { Id = Guid.NewGuid(), NomeCompleto = "Gabriela", Email = "gabriela@faculdade.edu" },
        new Estudante { Id = Guid.NewGuid(), NomeCompleto = "Lia", Email = "lia@faculdade.edu" }
    };

    public void Save(Estudante estudante) => _lista.Add(estudante);

    public Estudante? GetByEmail(string email) =>
        _lista.FirstOrDefault(e => e.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

    public List<Estudante> GetAll() => _lista;
}