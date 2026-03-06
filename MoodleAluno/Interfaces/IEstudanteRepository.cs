using MoodleAluno.Entities;

namespace MoodleAluno.Interfaces;

public interface IEstudanteRepository
{
    void Save(Estudante estudante);
    Estudante? GetByEmail(string email);
    List<Estudante> GetAll();
}