using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class WishlistItemRepository : IWishlistItemRepository
{
    private readonly TravelBookingDbContext _context;
    public WishlistItemRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<WishlistItemModel>> GetAllAsync()
        => await _context.Set<WishlistItemModel>().ToListAsync();

    public async Task<WishlistItemModel?> GetByIdAsync(string id)
        => await _context.Set<WishlistItemModel>().FindAsync(id);

    public async Task<WishlistItemModel> CreateAsync(WishlistItemModel entity)
    {
        _context.Set<WishlistItemModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<WishlistItemModel> UpdateAsync(WishlistItemModel entity)
    {
        _context.Set<WishlistItemModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<WishlistItemModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
