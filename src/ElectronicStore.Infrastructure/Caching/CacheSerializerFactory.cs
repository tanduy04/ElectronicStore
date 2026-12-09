using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using ElectronicStore.Application.Common.Results;
using Microsoft.Extensions.Caching.Hybrid;

namespace ElectronicStore.Infrastructure.Caching;

/// <summary>
/// Stores cached values as JSON that comes back exactly as it went in. The JSON attributes on responses shape
/// what clients see (a cost price hidden when null, required members); they must not change what the cache keeps.
/// </summary>
internal sealed class CacheSerializerFactory : IHybridCacheSerializerFactory
{
    private static readonly JsonSerializerOptions Options = new()
    {
        TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { KeepEveryProperty } }
    };

    public bool TryCreateSerializer<T>([NotNullWhen(true)] out IHybridCacheSerializer<T>? serializer)
    {
        var serializerType = typeof(T).IsGenericType && typeof(T).GetGenericTypeDefinition() == typeof(Result<>)
            ? typeof(ResultSerializer<>).MakeGenericType(typeof(T).GetGenericArguments())
            : typeof(JsonSerializer<T>);

        serializer = (IHybridCacheSerializer<T>)Activator.CreateInstance(serializerType)!;
        return true;
    }

    private static void KeepEveryProperty(JsonTypeInfo type)
    {
        foreach (var property in type.Properties)
        {
            property.ShouldSerialize = null;
            property.IsRequired = false;
        }
    }

    private sealed class JsonSerializer<T> : IHybridCacheSerializer<T>
    {
        public T Deserialize(ReadOnlySequence<byte> source)
        {
            var reader = new Utf8JsonReader(source);
            return JsonSerializer.Deserialize<T>(ref reader, Options)!;
        }

        public void Serialize(T value, IBufferWriter<byte> target)
        {
            using var writer = new Utf8JsonWriter(target);
            JsonSerializer.Serialize(writer, value, Options);
        }
    }

    /// <summary>Only successes are cached, so the value alone is stored and a success is rebuilt around it.</summary>
    private sealed class ResultSerializer<TValue> : IHybridCacheSerializer<Result<TValue>>
    {
        private readonly JsonSerializer<TValue> _value = new();

        public Result<TValue> Deserialize(ReadOnlySequence<byte> source) => Result.Success(_value.Deserialize(source));

        public void Serialize(Result<TValue> value, IBufferWriter<byte> target) => _value.Serialize(value.Value, target);
    }
}
