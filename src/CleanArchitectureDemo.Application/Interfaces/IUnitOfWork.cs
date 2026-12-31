
using CleanArchitectureDemo.Application.Interfaces.Repositories;

namespace CleanArchitectureDemo.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IMemberRepository Members { get; }

    Task<int> CompleteAsync();

    Task ExecuteInTransactionAsync(Func<Task> operation);

    Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation);
}
