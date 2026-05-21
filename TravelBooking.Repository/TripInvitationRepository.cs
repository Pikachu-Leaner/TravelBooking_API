using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class TripInvitationRepository : ITripInvitationRepository
{
    private readonly TravelBookingDbContext _context;
    public TripInvitationRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<TripInvitationModel>> GetAllAsync()
        => await _context.Set<TripInvitationModel>().ToListAsync();

    public async Task<TripInvitationModel?> GetByIdAsync(string id)
        => await _context.Set<TripInvitationModel>().FindAsync(id);

    public async Task<TripInvitationModel> CreateAsync(TripInvitationModel entity)
    {
        _context.Set<TripInvitationModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<TripInvitationModel> UpdateAsync(TripInvitationModel entity)
    {
        _context.Set<TripInvitationModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<TripInvitationModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
