using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class CommentRepository : ICommentRepository
{
    private readonly TravelBookingDbContext _context;
    public CommentRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<CommentModel>> GetAllAsync()
        => await _context.Set<CommentModel>().ToListAsync();

    public async Task<CommentModel?> GetByIdAsync(string id)
        => await _context.Set<CommentModel>().FindAsync(id);

    public async Task<CommentModel> CreateAsync(CommentModel entity)
    {
        _context.Set<CommentModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<CommentModel> UpdateAsync(CommentModel entity)
    {
        _context.Set<CommentModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<CommentModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
