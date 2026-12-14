using System.Text.Json;

namespace Works4me.Xurrent.Rest.Serialization
{
    /// <summary>
    /// Provides shared JSON serializer options configured with Xurrent SDK converters.
    /// </summary>
    internal static class SerializationConfiguration
    {
        public static JsonSerializerOptions XurrentJsonOptions { get; } = new()
        {
            Converters =
            {
                new XurrentJsonConverterFactory()
            }
        };
    }
}
