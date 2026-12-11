using Microsoft.AspNetCore.Mvc;
using teste.Models;
using teste.Data;
using Microsoft.EntityFrameworkCore;

namespace teste.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicosController:ControllerBase
    {
        private readonly AppDbContext _db;

        public ServicosController(AppDbContext db)
        {
            _db=db;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var servicos=await _db.Servicos.ToListAsync();

            return Ok(servicos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            Servico? servico=await _db.Servicos.FindAsync(id);

            if (servico==null)
            {
                return NotFound();
            }

            return Ok(servico);
        }

        [HttpPost]
        public async Task<IActionResult> Post(Servico servico)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _db.Servicos.Add(servico);

            await _db.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id=servico.Id },
                servico
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Servico servico)
        {
            if (id!=servico.Id)
            {
                return BadRequest("O ID do URL não corresponde ao ID do serviço");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            Servico? servicoExistente=await _db.Servicos.FindAsync(id);

            if (servicoExistente==null)
            {
                return NotFound();
            }

            servicoExistente.Nome=servico.Nome;
            servicoExistente.Descricao=servico.Descricao;
            servicoExistente.Preco=servico.Preco;

            await _db.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            Servico? servico=await _db.Servicos.FindAsync(id);

            if (servico==null)
            {
                return NotFound();
            }

            _db.Servicos.Remove(servico);

            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}