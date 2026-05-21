using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class WishlistRepository : IWishlistRepository
{
    private readonly TravelBookingDbContext _context;
    public WishlistRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<WishlistModel>> GetAllAsync()
        => await _context.Set<WishlistModel>().ToListAsync();

    public async Task<WishlistModel?> GetByIdAsync(string id)
        => await _context.Set<WishlistModel>().FindAsync(id);

    public async Task<WishlistModel> CreateAsync(WishlistModel entity)
    {
        _context.Set<WishlistModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<WishlistModel> UpdateAsync(WishlistModel entity)
    {
        _context.Set<WishlistModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<WishlistModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
