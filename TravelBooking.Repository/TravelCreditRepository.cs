using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class TravelCreditRepository : ITravelCreditRepository
{
    private readonly TravelBookingDbContext _context;
    public TravelCreditRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<TravelCreditModel>> GetAllAsync()
        => await _context.Set<TravelCreditModel>().ToListAsync();

    public async Task<TravelCreditModel?> GetByIdAsync(string id)
        => await _context.Set<TravelCreditModel>().FindAsync(id);

    public async Task<TravelCreditModel> CreateAsync(TravelCreditModel entity)
    {
        _context.Set<TravelCreditModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<TravelCreditModel> UpdateAsync(TravelCreditModel entity)
    {
        _context.Set<TravelCreditModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<TravelCreditModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
