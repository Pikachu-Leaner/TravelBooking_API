using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class MessageThreadRepository : IMessageThreadRepository
{
    private readonly TravelBookingDbContext _context;
    public MessageThreadRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<MessageThreadModel>> GetAllAsync()
        => await _context.Set<MessageThreadModel>().ToListAsync();

    public async Task<MessageThreadModel?> GetByIdAsync(string id)
        => await _context.Set<MessageThreadModel>().FindAsync(id);

    public async Task<MessageThreadModel> CreateAsync(MessageThreadModel entity)
    {
        _context.Set<MessageThreadModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<MessageThreadModel> UpdateAsync(MessageThreadModel entity)
    {
        _context.Set<MessageThreadModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<MessageThreadModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
