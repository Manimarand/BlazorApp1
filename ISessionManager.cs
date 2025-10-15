namespace BlazorApp1
{
    public interface ISessionManager
    {
        void Set<T>(string key, T value);
        Task SetAsync<T>(string key, T value);
        bool TryGet<T>(string key, out T value);
        Task RemoveAsync(string key);
        Task ClearAsync();
    }
}
