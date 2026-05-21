using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class ReviewRepository : IReviewRepository
{
    private readonly TravelBookingDbContext _context;
    public ReviewRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<ReviewModel>> GetAllAsync()
        => await _context.Set<ReviewModel>().ToListAsync();

    public async Task<ReviewModel?> GetByIdAsync(string id)
        => await _context.Set<ReviewModel>().FindAsync(id);

    public async Task<ReviewModel> CreateAsync(ReviewModel entity)
    {
        _context.Set<ReviewModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<ReviewModel> UpdateAsync(ReviewModel entity)
    {
        _context.Set<ReviewModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<ReviewModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
