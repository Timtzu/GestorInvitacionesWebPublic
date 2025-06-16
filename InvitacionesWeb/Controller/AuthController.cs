using InvitacionesWeb.Client.Model;
using InvitacionesWeb.Client.Pages;
using InvitacionesWeb.DbService;
using InvitacionesWeb.JwtServicio;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


namespace InvitacionesWeb.Controller
{
    [Authorize(Policy = "AllUsers")]
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMongoRepository<Usuario> _usuarioRepository;
        private readonly IJwtService _jwtService;
        private PasswordHasher _ph;
        public AuthController(IMongoRepository<Usuario> usuarioRepository, IJwtService jwtService) {
            _usuarioRepository = usuarioRepository;
            _jwtService = jwtService;
            _ph = new PasswordHasher();
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        { 
           
            Usuario user = await _usuarioRepository.GetByFilterAsync(u => u.NombreUsuario == model.Username || u.CorreoElectronico == model.Username);
            if (user == null)
            {
                return Unauthorized("usuario o contraseña invalidos");
            }
            if (!(_ph.VerifyPassword(model.Password, user.hashedString)))
                return Unauthorized("usuario o contraseña invalidos");

            var userRole = user.Rol;
            if (userRole == null || userRole.Equals("unauthorized"))
                return Unauthorized("El usuario no esta autorizado");

            var token = _jwtService.GenerateToken(user);
            // Set the auth_token cookie
            Response.Cookies.Append("auth_token", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });

            return Ok(new { Token = token });
        }
        [Authorize(Policy = "AdminOnly")]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Usuario usuario)
        {
            //validar campos
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            // Asegurarse de que el usuario no exista
            var existingUser = await _usuarioRepository.GetByFilterAsync(u => u.NombreUsuario == usuario.NombreUsuario);
            if (existingUser != null)
                return BadRequest("El usuario ya existe");
            else {
                //asegurarse de que el nuevo usuario no use el mismo contacto que un usuario existente
                var usuarioConMismoContacto = await _usuarioRepository.GetByFilterAsync(u => u.CorreoElectronico == usuario.CorreoElectronico || u.Telefono == usuario.Telefono);
                if (usuarioConMismoContacto != null)
                {
                    return BadRequest("Un usuario ya esta registrado con el mismo correo o telefono");
                }
            }
            var hashedPassword = _ph.HashPassword(usuario.hashedString);
            usuario.hashedString = hashedPassword;
            usuario.Id = null; 
            await _usuarioRepository.CreateAsync(usuario);

            return Ok(new { Message = "User registered successfully", Username = usuario.NombreUsuario });
        }
        [Authorize(Policy = "AdminOnly")]
        [HttpGet]
        public async Task<ActionResult<List<Usuario>>> GetAll()
        {
            var Usuarios = await _usuarioRepository.GetAllAsync();
            return Ok(Usuarios);
        }

        
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("auth_token");
            return Ok();
        }

        // GET by ID
        [Authorize(Policy = "AdminOnly")]
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(string id)
        {
            var Usuario = await _usuarioRepository.GetByFilterAsync(u => u.Id == id);
            if (Usuario == null) return NotFound();
            return Ok(Usuario);
        }

        // PUT (Update)
        [Authorize(Policy = "AdminOnly")]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Usuario usuario)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            //asegurarse de que el nuevo usuario no use el mismo contacto que un usuario existente
            var usuarioConMismoContacto = await _usuarioRepository.GetByFilterAsync(u => (u.CorreoElectronico == usuario.CorreoElectronico || u.Telefono == usuario.Telefono) && usuario.Id != u.Id);
            if (usuarioConMismoContacto != null)
            {
                return BadRequest("Un usuario ya esta registrado con el mismo correo o telefono");
            }
            var hashedPassword = _ph.HashPassword(usuario.hashedString!);
            usuario.hashedString = hashedPassword;
            await _usuarioRepository.UpdateAsync(id, usuario);
            return NoContent();
        }

        // DELETE
        [Authorize(Policy = "AdminOnly")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            var Usuario = await GetById(id);
            if (Usuario == null) return NotFound();
            await _usuarioRepository.DeleteAsync(id);
            return NoContent();
        }
        
        [HttpGet("user-claims")]
        public IActionResult GetUserClaims()
        {
            
            var claims = User.Claims.Select(c => new { Type = c.Type, Value = c.Value }).ToList();
            return Ok(claims);
        }
    }
}
