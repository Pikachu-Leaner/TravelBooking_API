using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class PromotionRepository : IPromotionRepository
{
    private readonly TravelBookingDbContext _context;
    public PromotionRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<PromotionModel>> GetAllAsync()
        => await _context.Set<PromotionModel>().ToListAsync();

    public async Task<PromotionModel?> GetByIdAsync(string id)
        => await _context.Set<PromotionModel>().FindAsync(id);

    public async Task<PromotionModel> CreateAsync(PromotionModel entity)
    {
        _context.Set<PromotionModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<PromotionModel> UpdateAsync(PromotionModel entity)
    {
        _context.Set<PromotionModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<PromotionModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
