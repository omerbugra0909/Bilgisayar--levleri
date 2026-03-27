using Bilgisayarİşlevleri.Data;
using Bilgisayarİşlevleri.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bilgisayarİşlevleri.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BilgisayarApiController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Bilgisayar>> GetAll()
        {
            return Ok(BilgisayarRepository.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<Bilgisayar> GetById(int id)
        {
            var item = BilgisayarRepository.GetById(id);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public ActionResult<Bilgisayar> Create([FromBody] Bilgisayar model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var added = BilgisayarRepository.Add(model);
            return CreatedAtAction(nameof(GetById), new { id = added.Id }, added);
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] Bilgisayar model)
        {
            if (id != model.Id)
                return BadRequest("ID eşleşmiyor.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = BilgisayarRepository.Update(id, model);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var deleted = BilgisayarRepository.Remove(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}