using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class PropertyRepository : IPropertyRepository
{
    private readonly TravelBookingDbContext _context;
    public PropertyRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<PropertyModel>> GetAllAsync()
        => await _context.Set<PropertyModel>().ToListAsync();

    public async Task<PropertyModel?> GetByIdAsync(string id)
        => await _context.Set<PropertyModel>().FindAsync(id);

    public async Task<PropertyModel> CreateAsync(PropertyModel entity)
    {
        _context.Set<PropertyModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<PropertyModel> UpdateAsync(PropertyModel entity)
    {
        _context.Set<PropertyModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<PropertyModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
