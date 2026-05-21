using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class TravelRepository : ITravelRepository
{
    private readonly TravelBookingDbContext _context;
    public TravelRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<TravelModel>> GetAllAsync()
        => await _context.Set<TravelModel>().ToListAsync();

    public async Task<TravelModel?> GetByIdAsync(string id)
        => await _context.Set<TravelModel>().FindAsync(id);

    public async Task<TravelModel> CreateAsync(TravelModel entity)
    {
        _context.Set<TravelModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<TravelModel> UpdateAsync(TravelModel entity)
    {
        _context.Set<TravelModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<TravelModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
