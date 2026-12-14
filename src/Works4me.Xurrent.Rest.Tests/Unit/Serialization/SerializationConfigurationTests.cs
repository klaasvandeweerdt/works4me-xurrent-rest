using System.Text.Json;
using Works4me.Xurrent.Rest.Serialization;
using Xunit;

namespace Works4me.Xurrent.Rest.Tests.Unit.Serialization
{
    public class SerializationConfigurationTests
    {
        [Fact]
        public void XurrentJsonOptions_RegistersConverterFactory()
        {
            JsonSerializerOptions options = SerializationConfiguration.XurrentJsonOptions;

            Assert.IsType<XurrentJsonConverterFactory>(Assert.Single(options.Converters));
        }

        [Fact]
        public void XurrentJsonOptions_ReusesTheSameInstance()
        {
            JsonSerializerOptions first = SerializationConfiguration.XurrentJsonOptions;
            JsonSerializerOptions second = SerializationConfiguration.XurrentJsonOptions;

            Assert.Same(first, second);
        }
    }
}
