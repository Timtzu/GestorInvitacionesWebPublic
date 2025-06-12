using InvitacionesWeb.DbService;
using InvitacionesWeb.Client.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvitacionesWeb.Controller
{
    [Route("api/[Controller]")]
    [ApiController]
    [Authorize(Policy = "AllUsers")]
    public class EmpleadoController : ControllerBase
    {
        private readonly IMongoRepository<Empleado> _empladoRepo;

        public EmpleadoController(IMongoRepository<Empleado> invitacionesRepo)
        {
            _empladoRepo = invitacionesRepo;
        }
        // GET all
        [HttpGet]
        public async Task<ActionResult<List<Empleado>>> GetAll()
        {
            var empleados = await _empladoRepo.GetAllAsync();
            return Ok(empleados); 
        }

        // GET by ID
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(string id)
        {
            var empleado = await _empladoRepo.GetByFilterAsync(u => u.Id == id);
            if (empleado == null) return NotFound();
            return Ok(empleado);
        }

        [HttpGet("noEmpleado/{noEmpleado}")]
        public async Task<ActionResult> GetByNoEmpledo(int noEmpleado)
        {
            var empleado = await _empladoRepo.GetByFilterAsync(u => u.NoEmpleado == noEmpleado);
            if (empleado == null) return NotFound();
            return Ok(empleado);
        }
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Empleado nuevoEmpleado)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _empladoRepo.CreateAsync(nuevoEmpleado);
            var empleadoCreado = await _empladoRepo.GetByFilterAsync(i => i.NoEmpleado == nuevoEmpleado.NoEmpleado);
            if (empleadoCreado == null) return StatusCode(500, "ups no se realizo la insersion ");
            return Ok(empleadoCreado);
        }

        // PUT (Update)
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Empleado nuevoEmpleado)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var empleadoActualizar = await GetById(id);
            if (empleadoActualizar == null)
            {
                return NotFound($"no exite un registro con id {id}");
            }
            nuevoEmpleado.Id = id;
            await _empladoRepo.UpdateAsync(id, nuevoEmpleado);
            return NoContent();
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            var empleado = await GetById(id);
            if (empleado == null) return NotFound();
            await _empladoRepo.DeleteAsync(id);
            return NoContent();
        }
    }
}
