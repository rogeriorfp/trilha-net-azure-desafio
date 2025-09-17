using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;
using TrilhaNetAzureDesafio.Context;
using TrilhaNetAzureDesafio.Models;

namespace TrilhaNetAzureDesafio.Controllers;

[ApiController]
[Route("[controller]")]
public class FuncionarioController : ControllerBase
{
    private readonly RHContext _context;
    private readonly TableClient tableClient;

    public FuncionarioController(RHContext context, TableClient tableClient)
    {
        _context = context;
        this.tableClient = tableClient;
    }

    [HttpGet("{id:int}")]
    public IActionResult ObterPorId(int id) =>
        _context.Funcionarios.Find(id) is Funcionario funcionario ?
            Ok(funcionario) :
            NotFound();


    [HttpPost]
    public IActionResult Criar(Funcionario funcionario)
    {
        _context.Funcionarios.Add(funcionario);
        _context.SaveChanges();

        var funcionarioLog = new FuncionarioLog(funcionario, TipoAcao.Inclusao, funcionario.Departamento, Guid.CreateVersion7().ToString());

        tableClient.UpsertEntity(funcionarioLog);
        return CreatedAtAction(nameof(ObterPorId), new { id = funcionario.Id }, funcionario);
    }

    [HttpPut("{id:int}")]
    public IActionResult Atualizar(int id, Funcionario funcionario)
    {
        var funcionarioBanco = _context.Funcionarios.Find(id);

        if (funcionarioBanco is null)
            return NotFound();

        funcionarioBanco.Nome = funcionario.Nome;
        funcionarioBanco.Endereco = funcionario.Endereco;
        funcionarioBanco.Departamento = funcionario.Departamento;
        funcionarioBanco.Ramal = funcionario.Ramal;
        funcionarioBanco.Salario = funcionario.Salario;
        funcionarioBanco.EmailProfissional = funcionario.EmailProfissional;

        _context.SaveChanges();

        var funcionarioLog = new FuncionarioLog(funcionarioBanco, TipoAcao.Atualizacao, funcionarioBanco.Departamento, Guid.CreateVersion7().ToString());

        tableClient.UpsertEntity(funcionarioLog);
        return Ok();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Deletar(int id)
    {
        var funcionarioBanco = _context.Funcionarios.Find(id);

        if (funcionarioBanco is null)
            return NotFound();

        _context.Funcionarios.Remove(funcionarioBanco);
        _context.SaveChanges();

        var funcionarioLog = new FuncionarioLog(funcionarioBanco, TipoAcao.Remocao, funcionarioBanco.Departamento, Guid.CreateVersion7().ToString());

        tableClient.UpsertEntity(funcionarioLog);
        return NoContent();
    }
}
