using InvitacionesWeb.Client.Model;
using InvitacionesWeb.DbService;
using InvitacionesWeb.Model;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

public class UsuarioMongoRepository : MongoRepositoryBase<UsuarioMongo>, IMongoRepository<UsuarioMongo>
{
    public UsuarioMongoRepository(IOptions<MongoDbSettings> mongoDbSettings)
        : base(mongoDbSettings, "Users") // Matches Identity's default collection name
    {
    }

    // Example custom method: Find user by email
    public async Task<UsuarioMongo> GetByEmailAsync(string email)
    {
        return await _collection.Find(u => u.Email == email).FirstOrDefaultAsync();
    }

    // Example custom method: Get all users with a specific telefono
    public async Task<List<UsuarioMongo>> GetByTelefonoAsync(string telefono)
    {
        return await _collection.Find(u => u.PhoneNumber == telefono).ToListAsync();
    }

    // Override base methods if needed, but typically UserManager handles these
    public new async Task CreateAsync(UsuarioMongo entity)
    {
        await base.CreateAsync(entity);
    }

    public new async Task UpdateAsync(string id, UsuarioMongo entity)
    {
        await base.UpdateAsync(id, entity);
    }

    public new async Task DeleteAsync(string id)
    {
        await base.DeleteAsync(id);
    }
}