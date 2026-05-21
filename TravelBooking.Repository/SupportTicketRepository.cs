using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class SupportTicketRepository : ISupportTicketRepository
{
    private readonly TravelBookingDbContext _context;
    public SupportTicketRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<SupportTicketModel>> GetAllAsync()
        => await _context.Set<SupportTicketModel>().ToListAsync();

    public async Task<SupportTicketModel?> GetByIdAsync(string id)
        => await _context.Set<SupportTicketModel>().FindAsync(id);

    public async Task<SupportTicketModel> CreateAsync(SupportTicketModel entity)
    {
        _context.Set<SupportTicketModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<SupportTicketModel> UpdateAsync(SupportTicketModel entity)
    {
        _context.Set<SupportTicketModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<SupportTicketModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
