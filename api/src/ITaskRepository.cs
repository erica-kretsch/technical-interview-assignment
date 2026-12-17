namespace TaskManager.Api;

public interface ITaskRepository
{
    IAsyncEnumerable<UserTask> GetAllAsync(CancellationToken cancellationToken = default);
    IAsyncEnumerable<UserTask> GetFilteredAsync(bool? done, UserTaskPriority? priority, CancellationToken cancellationToken = default);
    Task<UserTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<UserTask> CreateAsync(UserTask task, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(UserTask task, CancellationToken cancellationToken = default);
    Task<bool> SetDoneAsync(Guid id, bool isDone, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
