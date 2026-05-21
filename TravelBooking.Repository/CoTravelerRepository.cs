using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class CoTravelerRepository : ICoTravelerRepository
{
    private readonly TravelBookingDbContext _context;
    public CoTravelerRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<CoTravelerModel>> GetAllAsync()
        => await _context.Set<CoTravelerModel>().ToListAsync();

    public async Task<CoTravelerModel?> GetByIdAsync(string id)
        => await _context.Set<CoTravelerModel>().FindAsync(id);

    public async Task<CoTravelerModel> CreateAsync(CoTravelerModel entity)
    {
        _context.Set<CoTravelerModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<CoTravelerModel> UpdateAsync(CoTravelerModel entity)
    {
        _context.Set<CoTravelerModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<CoTravelerModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
