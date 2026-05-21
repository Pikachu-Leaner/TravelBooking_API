using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class MessageRepository : IMessageRepository
{
    private readonly TravelBookingDbContext _context;
    public MessageRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<MessageModel>> GetAllAsync()
        => await _context.Set<MessageModel>().ToListAsync();

    public async Task<MessageModel?> GetByIdAsync(string id)
        => await _context.Set<MessageModel>().FindAsync(id);

    public async Task<MessageModel> CreateAsync(MessageModel entity)
    {
        _context.Set<MessageModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<MessageModel> UpdateAsync(MessageModel entity)
    {
        _context.Set<MessageModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<MessageModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
