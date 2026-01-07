using Microsoft.AspNetCore.Mvc;
using Repertorio.Api.Application.Interfaces;
using Repertorio.Api.DTOs.SetList;

namespace Repertorio.Api.Controllers.SetList;

[ApiController]
[Route("api/setlists")]
public class SetlistController : ControllerBase
{
  private readonly ISetlistService _setlistService;

  public SetlistController(ISetlistService setlistService)
  {
    _setlistService = setlistService;
  }

  // ---------------- SETLIST ----------------

  [HttpGet]
  public async Task<IActionResult> ObterTodos()
  {
    try
    {
      var setlists = await _setlistService.ObterTodosAsync();
      return Ok(setlists);
    }
    catch (Exception)
    {
      return BadRequest("Erro ao buscar setlists.");
    }
  }

  [HttpGet("{id:guid}")]
  public async Task<IActionResult> ObterPorId(Guid id)
  {
    try
    {
      var setlist = await _setlistService.ObterPorIdAsync(id);

      if (setlist is null) return NotFound();

      return Ok(setlist);
    }
    catch (Exception ex)
    {
      return BadRequest("Erro ao buscar setlist. " + ex.Message);
    }
  }

  [HttpPost]
  public async Task<IActionResult> Criar([FromBody] CriarSetlistRequestDTO dto)
  {
    try
    {
      if (!ModelState.IsValid) return BadRequest(ModelState);

      var setlist = await _setlistService.CriarAsync(dto);

      return Created("", setlist);
    }
    catch (Exception ex)
    {
      return BadRequest("Erro ao criar setlist. " + ex.Message);
    }
  }

  [HttpPatch("{id:guid}")]
  public async Task<IActionResult> Editar(
      Guid id,
      [FromBody] EditarSetlistRequestDTO dto)
  {
    try
    {
      if (!ModelState.IsValid) return BadRequest(ModelState);

      var atualizado = await _setlistService.EditarAsync(id, dto);

      if (!atualizado) return NotFound();

      return NoContent();
    }
    catch (Exception ex)
    {
      return BadRequest("Erro ao atualizar setlist. " + ex.Message);
    }
  }

  [HttpDelete("{id:guid}")]
  public async Task<IActionResult> Excluir(Guid id)
  {
    try
    {
      var removido = await _setlistService.ExcluirAsync(id);

      if (!removido) return NotFound();

      return NoContent();
    }
    catch (Exception ex)
    {
      return BadRequest("Erro ao excluir setlist. " + ex.Message);
    }
  }

  // ---------------- MÚSICAS NO SETLIST ----------------

  [HttpPost("{setlistId:guid}/musicas")]
  public async Task<IActionResult> AdicionarMusica(
      Guid setlistId,
      [FromBody] AdicionarMusicaSetlistRequestDTO dto)
  {
    try
    {
      if (!ModelState.IsValid) return BadRequest(ModelState);

      var sucesso = await _setlistService.AdicionarMusicaAsync(setlistId, dto);

      if (!sucesso)
        return BadRequest("Não foi possível adicionar a música ao setlist.");

      return NoContent();
    }
    catch (Exception ex)
    {
      return BadRequest("Erro ao adicionar música ao setlist. " + ex.Message);
    }
  }

  [HttpDelete("{setlistId:guid}/musicas/{musicaId:guid}")]
  public async Task<IActionResult> RemoverMusica(
      Guid setlistId,
      Guid musicaId)
  {
    try
    {
      var sucesso = await _setlistService.RemoverMusicaAsync(setlistId, musicaId);

      if (!sucesso) return NotFound();

      return NoContent();
    }
    catch (Exception ex)
    {
      return BadRequest("Erro ao remover música do setlist. " + ex.Message);
    }
  }
}
