using InvitacionesWeb.DbService;
using InvitacionesWeb.Client.Model;
using Microsoft.Extensions.Options;

namespace InvitacionesWeb.DbService
{
    public class UsuarioRepository : MongoRepositoryBase<Usuario>
    {
        public UsuarioRepository(IOptions<MongoDbSettings> mongoDbSettings)
            : base(mongoDbSettings, "Usuario")
        {
        }
    }
}
