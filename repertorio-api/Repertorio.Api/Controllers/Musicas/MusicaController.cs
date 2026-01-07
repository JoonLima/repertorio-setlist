using Microsoft.AspNetCore.Mvc;
using Repertorio.Api.Application.DTOs.Musica;
using Repertorio.Api.Application.Interfaces;

namespace Repertorio.Api.Controllers.Musicas
{
    [ApiController]
    [Route("api/musicas")]
    public class MusicaController : ControllerBase
    {
        private readonly IMusicaService _musicaService;

        public MusicaController(IMusicaService musicaService)
        {
            _musicaService = musicaService;
        }

        [HttpGet]
        public async Task<IActionResult> ObterTodos()
        {
            try
            {
                var musicas = await _musicaService.ObterTodosAsync();
                return Ok(musicas);
            }
            catch (Exception ex)
            {
                return BadRequest("Ocorreu um erro interno no servidor. Mensagem: " + ex.Message);
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> ObterPorId(Guid id)
        {
            try
            {
                var musica = await _musicaService.ObterPorIdAsync(id);

                if (musica is null) return NotFound();

                return Ok(musica);
            }
            catch (Exception ex)
            {
                return BadRequest("Ocorreu um erro interno no servidor. Mensagem: " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] CriarMusicaRequestDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var musicaCriada = await _musicaService.CriarAsync(dto);
                return Created("", musicaCriada);
            }
            catch (Exception ex)
            {
                return BadRequest("Ocorreu um erro interno no servidor. Mensagem: " + ex.Message);
            }
        }

        [HttpPatch("{id:guid}")]
        public async Task<IActionResult> Editar(Guid id, [FromBody] EditarMusicaRequestDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var atualizado = await _musicaService.EditarAsync(id, dto);

                if (!atualizado) return BadRequest("Erro ao atualizar a música.");

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest("Ocorreu um erro interno no servidor. Mensagem: " + ex.Message);
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Excluir(Guid id)
        {
            var removido = await _musicaService.ExcluirAsync(id);

            if (!removido) return BadRequest("Erro ao excluir a música.");

            return NoContent();
        }
    }
}
