using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class UserRepository : IUserRepository
{
    private readonly TravelBookingDbContext _context;
    public UserRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<UserModel>> GetAllAsync()
        => await _context.Set<UserModel>().ToListAsync();

    public async Task<UserModel?> GetByIdAsync(string id)
        => await _context.Set<UserModel>().FindAsync(id);

    public async Task<UserModel> CreateAsync(UserModel entity)
    {
        _context.Set<UserModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<UserModel> UpdateAsync(UserModel entity)
    {
        _context.Set<UserModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<UserModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
