using CleanArchitectureDemo.Application.Interfaces;
using CleanArchitectureDemo.Application.Interfaces.Repositories;
using CleanArchitectureDemo.Infrastructure.Persistence.DataContext;

namespace CleanArchitectureDemo.Infrastructure.Implementations;
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context,
        IMemberRepository member)
    {
        _context = context;
        Members = member;
    }

    public IMemberRepository Members { get; }

    public async Task<int> CompleteAsync() =>
        await _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();

    public async Task ExecuteInTransactionAsync(Func<Task> operation)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            await operation();
            await CompleteAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> func)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var result = await func();
            await CompleteAsync();
            await transaction.CommitAsync();
            return result;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}