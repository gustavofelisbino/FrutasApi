using Microsoft.AspNetCore.Mvc;
using FrutasApi.Models;

namespace FrutasApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FrutasController : ControllerBase
    {
        private static List<Frutas> frutas = new List<Frutas>();
        private static int NextId = 1;

        [HttpGet]
        public List<Frutas> Get()
        {
            return frutas;
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var frutaExistente = frutas.FirstOrDefault(f => f.Id == id);
            if (frutaExistente == null)
            {
                return NotFound();
            }
            return Ok(frutaExistente);
        }

        [HttpPost]
        public IActionResult Post(Frutas fruta)
        {
            fruta.Id = NextId++;
            frutas.Add(fruta);
            return CreatedAtAction(nameof(Get), new { id = fruta.Id }, fruta);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, Frutas frutaAtualizada)
        {
            var frutaExistente = frutas.FirstOrDefault(f => f.Id == id);
            if (frutaExistente == null)
            {
                return NotFound();
            }

            frutaExistente.Fruta = frutaAtualizada.Fruta;
            frutaExistente.Valor = frutaAtualizada.Valor;
            frutaExistente.DataVencimento = frutaAtualizada.DataVencimento;

            return Ok(frutaExistente);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var frutaExistente = frutas.FirstOrDefault(f => f.Id == id);
            if (frutaExistente == null)
            {
                return NotFound();
            }

            frutas.Remove(frutaExistente);
            return NoContent();
        }
    }
}