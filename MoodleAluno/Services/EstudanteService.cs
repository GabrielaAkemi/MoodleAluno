using MoodleAluno.Entities;
using MoodleAluno.Interfaces;

namespace MoodleAluno.Services;

public class EstudanteService
{
    private readonly IEstudanteRepository _repository;

    public EstudanteService(IEstudanteRepository repository)
    {
        _repository = repository;
    }

    public string Matricular(Estudante estudante)
    {
        if (string.IsNullOrWhiteSpace(estudante.NomeCompleto))
            return "O nome não pode ser nulo ou vazio.";

        if (estudante.NomeCompleto.Length > 50)
            return "O nome deve ter no máximo 50 caracteres.";

        if (!estudante.Email.EndsWith("@faculdade.edu"))
            return "O e-mail deve terminar com @faculdade.edu";

        var existingStudent = _repository.GetByEmail(estudante.Email);
        if (existingStudent != null)
            return "O aluno com este endereço de e-mail já está matriculado.";

        estudante.Id = Guid.NewGuid();
        _repository.Save(estudante);

        return "Success";
    }

    public List<Estudante> ListarTodos() => _repository.GetAll();
}