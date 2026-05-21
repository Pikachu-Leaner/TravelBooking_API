using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class FaqRepository : IFaqRepository
{
    private readonly TravelBookingDbContext _context;
    public FaqRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<FaqModel>> GetAllAsync()
        => await _context.Set<FaqModel>().ToListAsync();

    public async Task<FaqModel?> GetByIdAsync(string id)
        => await _context.Set<FaqModel>().FindAsync(id);

    public async Task<FaqModel> CreateAsync(FaqModel entity)
    {
        _context.Set<FaqModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<FaqModel> UpdateAsync(FaqModel entity)
    {
        _context.Set<FaqModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<FaqModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
