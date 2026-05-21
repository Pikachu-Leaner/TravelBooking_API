using TravelBooking.Core.Common;
using TravelBooking.Model;
using TravelBooking.Repository.Abstract;
using TravelBooking.Service.Abstract;
namespace TravelBooking.Service;
/// <summary>Threaded messaging between users</summary>
public class MessageService : IMessageService
{
    private readonly IMessageRepository _repository;

    public MessageService(IMessageRepository repository)
        => _repository = repository;

    public async Task<ApiResponse<IEnumerable<MessageModel>>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return ApiResponse<IEnumerable<MessageModel>>.Success(items);
    }

    public async Task<ApiResponse<MessageModel>> GetByIdAsync(string id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item is null
            ? ApiResponse<MessageModel>.Fail("Not found", 404)
            : ApiResponse<MessageModel>.Success(item);
    }

    public async Task<ApiResponse<MessageModel>> CreateAsync(MessageM request)
    {
        var entity = new MessageModel();
        // TODO: map request fields to entity
        var created = await _repository.CreateAsync(entity);
        return ApiResponse<MessageModel>.Success(created, "Created", 201);
    }

    public async Task<ApiResponse<MessageModel>> UpdateAsync(string id, MessageM request)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null) return ApiResponse<MessageModel>.Fail("Not found", 404);
        // TODO: map request fields to entity
        var updated = await _repository.UpdateAsync(entity);
        return ApiResponse<MessageModel>.Success(updated);
    }

    public async Task<ApiResponse<bool>> DeleteAsync(string id)
    {
        var result = await _repository.DeleteAsync(id);
        return result
            ? ApiResponse<bool>.Success(true, "Deleted")
            : ApiResponse<bool>.Fail("Not found", 404);
    }
}
