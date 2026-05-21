using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class BookingRepository : IBookingRepository
{
    private readonly TravelBookingDbContext _context;
    public BookingRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<BookingModel>> GetAllAsync()
        => await _context.Set<BookingModel>().ToListAsync();

    public async Task<BookingModel?> GetByIdAsync(string id)
        => await _context.Set<BookingModel>().FindAsync(id);

    public async Task<BookingModel> CreateAsync(BookingModel entity)
    {
        _context.Set<BookingModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<BookingModel> UpdateAsync(BookingModel entity)
    {
        _context.Set<BookingModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<BookingModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
