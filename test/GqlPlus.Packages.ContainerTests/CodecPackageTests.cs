using GqlPlus.Structures;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;
using Xunit;

namespace GqlPlus;

public class CodecPackageTests
{
  private sealed class StringEncoder : IEncoder<string>
  {
    public IGqlpValue Encode(string input) => throw new NotSupportedException();
  }

  [Fact]
  public void CodecRepositories_FromPackages_AreRegistered()
  {
    using ServiceProvider services = new ServiceCollection()
      .AddSingleton<ILoggerFactory, NullLoggerFactory>()
      .AddDecoders(builder => builder.AddDecoder<string>(_ => new NullDecoder<string>()))
      .AddEncoders(builder => builder.AddEncoder<string>(_ => new StringEncoder()))
      .BuildServiceProvider();

    services.GetRequiredService<IDecoderRepository>().DecoderFor<string>()().ShouldBeOfType<NullDecoder<string>>();
    services.GetRequiredService<IEncoderRepository>().EncoderFor<string>()().ShouldBeOfType<StringEncoder>();
  }
}
