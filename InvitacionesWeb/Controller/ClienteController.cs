using InvitacionesWeb.DbService;
using InvitacionesWeb.Client.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvitacionesWeb.Controller
{
    [Route("api/[Controller]")]
    [ApiController]
    [Authorize(Policy = "AllUsers")]
    public class ClienteController : ControllerBase
    {
        private readonly IMongoRepository<Cliente> _clienteRepo;

        public ClienteController(IMongoRepository<Cliente> clientesRepo)
        {
            _clienteRepo = clientesRepo;
        }
        // GET all
        [HttpGet]
        public async Task<ActionResult<List<Cliente>>> GetAll()
        {
            var Clientes = await _clienteRepo.GetAllAsync();
            return Ok(Clientes);
        }

        // GET by ID
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(string id)
        {
            var Cliente = await _clienteRepo.GetByFilterAsync(u => u.Id == id);
            if (Cliente == null) return NotFound();
            return Ok(Cliente);
        }

        
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Cliente nuevoCliente)
        {
            string telefono = nuevoCliente.NumeroTelefono;
            string correo = nuevoCliente.Correo;
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if ((await _clienteRepo.GetByFilterAsync(u => u.NumeroTelefono == telefono || u.Correo == correo)) != null)
            {
                return BadRequest("Ya existe un cliente con el mismo numero de telefono o correo electronico");
            }
            await _clienteRepo.CreateAsync(nuevoCliente);
            Cliente clienteCreado;
            
            if (!(telefono == null))
            {
                 clienteCreado = await _clienteRepo.GetByFilterAsync(i => i.NumeroTelefono == telefono);
            }
            else
            {
                 clienteCreado = await _clienteRepo.GetByFilterAsync(i => i.Correo == correo);
            }

            if (clienteCreado == null) return StatusCode(500, "ups no se realizo la insersion ");
            return Ok(clienteCreado);
        }

        // PUT (Update)
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Cliente nuevoCliente)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var ClienteActualizar = await GetById(id);
            if (ClienteActualizar == null)
            {
                return NotFound($"no exite un registro con id {id}");
            }
            nuevoCliente.Id = id;
            await _clienteRepo.UpdateAsync(id, nuevoCliente);
            return NoContent();
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            var Cliente = await GetById(id);
            if (Cliente == null) return NotFound();
            await _clienteRepo.DeleteAsync(id);
            return NoContent();
        }
    }
}
