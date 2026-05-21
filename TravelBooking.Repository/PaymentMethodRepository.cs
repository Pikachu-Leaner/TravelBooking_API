using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class PaymentMethodRepository : IPaymentMethodRepository
{
    private readonly TravelBookingDbContext _context;
    public PaymentMethodRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<PaymentMethodModel>> GetAllAsync()
        => await _context.Set<PaymentMethodModel>().ToListAsync();

    public async Task<PaymentMethodModel?> GetByIdAsync(string id)
        => await _context.Set<PaymentMethodModel>().FindAsync(id);

    public async Task<PaymentMethodModel> CreateAsync(PaymentMethodModel entity)
    {
        _context.Set<PaymentMethodModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<PaymentMethodModel> UpdateAsync(PaymentMethodModel entity)
    {
        _context.Set<PaymentMethodModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<PaymentMethodModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
