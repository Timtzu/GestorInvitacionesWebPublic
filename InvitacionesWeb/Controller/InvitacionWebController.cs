using InvitacionesWeb.DbService;
using InvitacionesWeb.Client.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static InvitacionesWeb.Utils.CapturadorSitios;
using MongoDB.Bson;
using System.Threading.Tasks;
using InvitacionesWeb.Utils;

namespace InvitacionesWeb.Controller
{
    [Route("api/[Controller]")]
    [ApiController]
    [Authorize(Policy = "AllUsers")]
    public class InvitacionWebController : ControllerBase
    {
        private readonly IMongoRepository<InvitacionWeb> _invitacionesRepo;

        public InvitacionWebController(IMongoRepository<InvitacionWeb> invitacionesRepo)
        {
            _invitacionesRepo = invitacionesRepo;
        }
        // GET all
        [HttpGet]
        public async Task<ActionResult<List<InvitacionWeb>>> GetAll()
        {
            var invitacionesWeb = await _invitacionesRepo.GetAllAsync();
            return Ok(invitacionesWeb); // Now returns ActionResult<List<InvitacionWeb>>
        }

        // GET by ID
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(string id)
        {
            var invitacionWeb = await _invitacionesRepo.GetByFilterAsync(u => u.Id == id);
            if (invitacionWeb == null) return NotFound();
            return Ok(invitacionWeb);
        }

        // POST (Create)
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] InvitacionWeb nuevaInvitacion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
           
            await _invitacionesRepo.CreateAsync(nuevaInvitacion);
            var invitacionCreada = await _invitacionesRepo.GetByFilterAsync(i => i.FechaSolicitud == nuevaInvitacion.FechaSolicitud);
            if (invitacionCreada == null) return StatusCode(500, "ups no se realizo la insersion ");
            return Ok(invitacionCreada);
        }

        // PUT (Update)
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] InvitacionWeb nuevaInvitacion)
        {
            
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var invitacionActualizar = await GetById(id);
            if (invitacionActualizar == null)
            {
                return NotFound($"no exite un registro con id {id}");
            }
            nuevaInvitacion.Id = id;
            await _invitacionesRepo.UpdateAsync(id, nuevaInvitacion);
            return NoContent();
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            var invitacionWeb = await GetById(id);
            if (invitacionWeb == null) return NotFound();
            await _invitacionesRepo.DeleteAsync(id);
            return NoContent();
        }

    }
}
