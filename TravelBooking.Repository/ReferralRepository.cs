using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class ReferralRepository : IReferralRepository
{
    private readonly TravelBookingDbContext _context;
    public ReferralRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<ReferralModel>> GetAllAsync()
        => await _context.Set<ReferralModel>().ToListAsync();

    public async Task<ReferralModel?> GetByIdAsync(string id)
        => await _context.Set<ReferralModel>().FindAsync(id);

    public async Task<ReferralModel> CreateAsync(ReferralModel entity)
    {
        _context.Set<ReferralModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<ReferralModel> UpdateAsync(ReferralModel entity)
    {
        _context.Set<ReferralModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<ReferralModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
