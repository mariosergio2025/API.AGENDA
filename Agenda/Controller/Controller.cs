using Agenda.Classes;
using Agenda.DBContext;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.Controller
{
    [Route("api/agenda")]
    public class Controller : ControllerBase
    {
        private readonly AppDbContext appDbContext;

        public Controller(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }
        [HttpGet]
        public ActionResult GetTodos()
        {
            return Ok(appDbContext.Agenda);
        }

        [HttpGet("{id}")]
        public ActionResult GetEspecifico(int id)
        {
            var agenda = appDbContext.Agenda.Find(id);
            if (agenda == null) 
                  return NotFound();
        
            return Ok(agenda);
        }

        [HttpPost]
        public ActionResult Create([FromBody] AgendaItens item)
        {
            var existing = appDbContext.Agenda.Find(item.Id);
            if (existing != null)
                return Conflict();

            appDbContext.Agenda.Add(item); // esta em memoria
            appDbContext.SaveChanges();

            return Created();//CreatedAtAction(nameof(GetEspecifico), new { id = item.Id }, item);
        }


        [HttpDelete("{id}")]
        public ActionResult DeleteItem(int id) 
        {
            var agenda = appDbContext.Agenda.Find(id);
            if (agenda == null)
                return NotFound();
            appDbContext.Agenda.Remove(agenda);
            appDbContext.SaveChanges();
            return NoContent();
        }

        [HttpPut("{id}")]
        public ActionResult Atualizacao(int id, AgendaItens item)
        {
            if (id != item.Id)
                return BadRequest();
            var existing = appDbContext.Agenda.Find(id);
            if (existing == null)
                return NotFound();
            existing.Nome = item.Nome;
            existing.TeleCel = item.TeleCel;
            existing.TeleFone = item.TeleFone;
            existing.Email = item.Email;
            appDbContext.Agenda.Update(existing);
            appDbContext.SaveChanges();

            return NoContent();

        }
    }
}
