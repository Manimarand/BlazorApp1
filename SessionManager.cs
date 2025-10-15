using System.Collections.Concurrent;

namespace BlazorApp1
{
    public class SessionManager : ISessionManager

    {

        private readonly ConcurrentDictionary<string, object?> _store = new();

        public void Set<T>(string key, T value)

        {

            _store[key] = value!;

        }
        public async Task SetAsync<T>(string key, T value)

        {

            _store[key] =  value!;

        }
        public  bool TryGet<T>(string key, out T value)

        {

            if (_store.TryGetValue(key, out var obj) && obj is T t)

            {

                value = t;

                return true;

            }

            value = default!;

            return false;

        }

        public Task RemoveAsync(string key)

        {

            _store.TryRemove(key, out _);

            return Task.CompletedTask;

        }

        public Task ClearAsync()

        {

            _store.Clear();

            return Task.CompletedTask;

        }
    }
    }
