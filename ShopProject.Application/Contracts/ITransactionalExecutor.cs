namespace ShopProject.Application.Contracts
{
    public interface ITransactionalExecutor
    {
        Task<T> ExecuteSerializableAsync<T>(
            Func<Task<T>> operation,
            Func<T, bool> shouldCommit);
    }
}
