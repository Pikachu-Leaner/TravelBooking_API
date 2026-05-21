using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class RewardPointRepository : IRewardPointRepository
{
    private readonly TravelBookingDbContext _context;
    public RewardPointRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<RewardPointModel>> GetAllAsync()
        => await _context.Set<RewardPointModel>().ToListAsync();

    public async Task<RewardPointModel?> GetByIdAsync(string id)
        => await _context.Set<RewardPointModel>().FindAsync(id);

    public async Task<RewardPointModel> CreateAsync(RewardPointModel entity)
    {
        _context.Set<RewardPointModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<RewardPointModel> UpdateAsync(RewardPointModel entity)
    {
        _context.Set<RewardPointModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<RewardPointModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
