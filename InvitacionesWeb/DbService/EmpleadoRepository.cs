using InvitacionesWeb.Client.Model;
using Microsoft.Extensions.Options;

namespace InvitacionesWeb.DbService
{
    public class EmpleadoRepository : MongoRepositoryBase<Empleado>
    {
        public EmpleadoRepository(IOptions<MongoDbSettings> mongoDbSettings)
            : base(mongoDbSettings, "Empleado")
        {
        }
    }
}
