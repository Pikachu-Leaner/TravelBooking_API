using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class PermissionRepository : IPermissionRepository
{
    private readonly TravelBookingDbContext _context;
    public PermissionRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<PermissionModel>> GetAllAsync()
        => await _context.Set<PermissionModel>().ToListAsync();

    public async Task<PermissionModel?> GetByIdAsync(string id)
        => await _context.Set<PermissionModel>().FindAsync(id);

    public async Task<PermissionModel> CreateAsync(PermissionModel entity)
    {
        _context.Set<PermissionModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<PermissionModel> UpdateAsync(PermissionModel entity)
    {
        _context.Set<PermissionModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<PermissionModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
