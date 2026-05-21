using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
namespace TravelBooking.Repository;
public class PaymentTransactionRepository : IPaymentTransactionRepository
{
    private readonly TravelBookingDbContext _context;
    public PaymentTransactionRepository(TravelBookingDbContext context) => _context = context;

    public async Task<IEnumerable<PaymentTransactionModel>> GetAllAsync()
        => await _context.Set<PaymentTransactionModel>().ToListAsync();

    public async Task<PaymentTransactionModel?> GetByIdAsync(string id)
        => await _context.Set<PaymentTransactionModel>().FindAsync(id);

    public async Task<PaymentTransactionModel> CreateAsync(PaymentTransactionModel entity)
    {
        _context.Set<PaymentTransactionModel>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<PaymentTransactionModel> UpdateAsync(PaymentTransactionModel entity)
    {
        _context.Set<PaymentTransactionModel>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        _context.Set<PaymentTransactionModel>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
