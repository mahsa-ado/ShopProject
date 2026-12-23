using System.Data;
using Microsoft.EntityFrameworkCore;
using ShopProject.Application.Contracts;

namespace ShopProject.Infrastructure.Persistence
{
    public sealed class EfTransactionalExecutor : ITransactionalExecutor
    {
        private readonly ProjectDbContext _dbContext;

        public EfTransactionalExecutor(ProjectDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<T> ExecuteSerializableAsync<T>(
            Func<Task<T>> operation,
            Func<T, bool> shouldCommit)
        {
            await using var transaction = await _dbContext.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);

            var result = await operation();
            if (shouldCommit(result))
            {
                await transaction.CommitAsync();
            }
            else
            {
                await transaction.RollbackAsync();
            }

            return result;
        }
    }
}
