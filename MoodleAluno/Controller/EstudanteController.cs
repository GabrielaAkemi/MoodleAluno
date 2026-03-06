using Microsoft.AspNetCore.Mvc;
using MoodleAluno.Entities;
using MoodleAluno.Services;

namespace MoodleAluno.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstudanteController : ControllerBase
{
    private readonly EstudanteService _service;

    public EstudanteController(EstudanteService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult Post([FromBody] Estudante estudante)
    {
        var resultado = _service.Matricular(estudante);

        if (resultado != "Success")
        {
            return BadRequest(new { erro = resultado });
        }

        return Ok(new { mensagem = "Matrícula realizada com sucesso!", dados = estudante });
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_service.ListarTodos());
    }
}