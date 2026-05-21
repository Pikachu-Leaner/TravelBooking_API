using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class RoleRepository : IRoleRepository
{
    private readonly TravelBookingDbContext _context;
    public RoleRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<RoleModel>> GetAllAsync()
        => await _context.Set<RoleModel>().ToListAsync();

    public async Task<RoleModel?> GetByIdAsync(string id)
        => await _context.Set<RoleModel>().FindAsync(id);

    public async Task<RoleModel> CreateAsync(RoleModel entity)
    {
        _context.Set<RoleModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<RoleModel> UpdateAsync(RoleModel entity)
    {
        _context.Set<RoleModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<RoleModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
