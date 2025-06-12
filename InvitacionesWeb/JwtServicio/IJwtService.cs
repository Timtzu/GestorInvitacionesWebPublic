using InvitacionesWeb.Client.Model;

namespace InvitacionesWeb.JwtServicio
{
    public interface IJwtService
    {
        string GenerateToken(Usuario user);
    }
}
