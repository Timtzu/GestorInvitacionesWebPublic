using InvitacionesWeb.Client.Model;
using InvitacionesWeb.DbService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace InvitacionesWeb.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AuditLogController : ControllerBase
    {
        private readonly IMongoRepository<AuditLog> _auditRepo;
        private readonly IConfiguration _configuration;
        public AuditLogController(IMongoRepository<AuditLog> auditRepo, IConfiguration configuration)
        {
           
            _auditRepo = auditRepo;
            _configuration = configuration;
        }


        [HttpPost]
        public async Task<IActionResult> CreateAuditLog([FromBody] AuditLogRequest request)
        {
            // Extract JWT from cookie
            if (!Request.Cookies.TryGetValue("auth_token", out var token))
            {
                return Unauthorized("No authentication token found.");
            }

            try
            {
                // Validate JWT
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!);
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _configuration["Jwt:Issuer"],
                    ValidAudience = _configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                }, out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;
             
                var username = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;

                if (string.IsNullOrEmpty(username))
                {
                    return Unauthorized("Invalid token: UserName not found.");
                }

                // Create audit log
                var auditLog = new AuditLog
                {
                    
                    Username = username ?? "Unknown",
                    Action = request.Action,
                    CollectionName = request.CollectionName,
                    ChangeDocument = request.ChangeDocument != null
                        ? BsonDocument.Parse(request.ChangeDocument.ToString())
                        : new BsonDocument(),
                    Timestamp = DateTime.UtcNow
                };

                await _auditRepo.CreateAsync(auditLog);
                return Ok();
            }
            catch (SecurityTokenException)
            {
                return Unauthorized("Invalid token.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error creating audit log: {ex.Message}");
            }
        }
    }
}
