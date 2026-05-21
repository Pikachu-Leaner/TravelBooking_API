using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class ExtraServiceRepository : IExtraServiceRepository
{
    private readonly TravelBookingDbContext _context;
    public ExtraServiceRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<ExtraServiceModel>> GetAllAsync()
        => await _context.Set<ExtraServiceModel>().ToListAsync();

    public async Task<ExtraServiceModel?> GetByIdAsync(string id)
        => await _context.Set<ExtraServiceModel>().FindAsync(id);

    public async Task<ExtraServiceModel> CreateAsync(ExtraServiceModel entity)
    {
        _context.Set<ExtraServiceModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<ExtraServiceModel> UpdateAsync(ExtraServiceModel entity)
    {
        _context.Set<ExtraServiceModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<ExtraServiceModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
