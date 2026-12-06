using Microsoft.AspNetCore.Mvc;
using teste.Models;
using teste.Data;

namespace teste.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicosController:ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(ServicosData.Servicos);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            Servico? servico=ServicosData.Servicos.FirstOrDefault(s=>s.Id==id);

            if (servico==null)
            {
                return NotFound();
            }

            return Ok(servico);
        }

        [HttpPost]
        public IActionResult Post(Servico servico)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            servico.Id=ServicosData.ProximoId++;

            ServicosData.Servicos.Add(servico);

            return CreatedAtAction
            (
                nameof(GetById),
                new {id=servico.Id},
                servico
            );
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, Servico servico)
        {
            if (id!=servico.Id)
            {
                return BadRequest("o ID do URL não corresponde ao ID do serviço");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            Servico? servicoExistente=ServicosData.Servicos.FirstOrDefault(s=>s.Id==id);

            if (servicoExistente==null)
            {
                return NotFound();
            }

            servicoExistente.Nome=servico.Nome;
            servicoExistente.Descricao=servico.Descricao;
            servicoExistente.Preco=servico.Preco;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            Servico? servico=ServicosData.Servicos.FirstOrDefault(s=>s.Id==id);

            if (servico==null)
            {
                return NotFound();
            }

            ServicosData.Servicos.Remove(servico);

            return NoContent();
        }
    }
}