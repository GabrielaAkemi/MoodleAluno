namespace MoodleAluno.Entities;

public class Estudante
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string NomeCompleto { get; set; } = string.Empty; 
    public string Email { get; set; } = string.Empty;
}
