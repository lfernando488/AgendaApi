using AgendaApi.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using static AgendaApi.DTOs.ContatoDtos;

namespace AgendaApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ContatosController(IContatoRepository repository) : ControllerBase
{
    /// <summary>Cria um novo contato.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar([FromBody] CriarContatoRequest request)
    {
        try
        {
            var criado = await repository.CriarAsync(request);
            return CreatedAtAction(nameof(Buscar), new { id = criado.Id }, criado);
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            return Conflict(new { message = "Já existe um contato com esta combinação de chave primária." });
        }
    }

    /// <summary>Busca contatos filtrando por Id, Nome, Email ou Telefone.</summary>
    [HttpGet("buscar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Buscar(
        [FromQuery] int? id,
        [FromQuery] string? nome,
        [FromQuery] string? email,
        [FromQuery] string? telefone)
    {
        if (!id.HasValue && string.IsNullOrWhiteSpace(nome) &&
            string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(telefone))
        {
            return BadRequest(new { message = "Informe ao menos um filtro: id, nome, email ou telefone." });
        }

        var resultados = await repository.BuscarAsync(id, nome, email, telefone);
        return Ok(resultados);
    }

    /// <summary>Lista todos os contatos com paginação.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarPaginado([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 100 ? 10 : pageSize;

        var resultado = await repository.ListarPaginadoAsync(page, pageSize);
        return Ok(resultado);
    }

    /// <summary>Atualiza todos os dados de um contato identificado pela PK composta (id, telefone, email).</summary>
    [HttpPut("{id:int}/{telefone}/{email}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AtualizarCompleto(
        int id,
        string telefone,
        string email,
        [FromBody] AtualizarContatoPutRequest request)
    {
        var atualizado = await repository.AtualizarCompletoAsync(id, telefone, email, request);
        return atualizado ? NoContent() : NotFound(new { message = "Contato não encontrado para a chave composta informada." });
    }

    /// <summary>Atualiza parcialmente um contato identificado pela PK composta (id, telefone, email).</summary>
    [HttpPatch("{id:int}/{telefone}/{email}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AtualizarParcial(
        int id,
        string telefone,
        string email,
        [FromBody] AtualizarContatoPatchRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nome) &&
            string.IsNullOrWhiteSpace(request.Telefone) &&
            string.IsNullOrWhiteSpace(request.Email))
        {
            return BadRequest(new { message = "Informe ao menos um campo para atualização." });
        }

        var atualizado = await repository.AtualizarParcialAsync(id, telefone, email, request);
        return atualizado ? NoContent() : NotFound(new { message = "Contato não encontrado para a chave composta informada." });
    }

    /// <summary>Exclui contatos por id, telefone e/ou email.</summary>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deletar(
        [FromQuery] int? id,
        [FromQuery] string? telefone,
        [FromQuery] string? email)
    {
        if (!id.HasValue && string.IsNullOrWhiteSpace(telefone) && string.IsNullOrWhiteSpace(email))
        {
            return BadRequest(new { message = "Informe ao menos um parâmetro (id, telefone ou email) para deletar." });
        }

        var removidos = await repository.DeletarAsync(id, telefone, email);
        if (removidos == 0)
            return NotFound(new { message = "Nenhum contato encontrado com os critérios informados." });

        return Ok(new { message = $"{removidos} contato(s) removido(s) com sucesso." });
    }
}