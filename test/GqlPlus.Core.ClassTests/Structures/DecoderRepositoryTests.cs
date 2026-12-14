using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus.Structures;

public class DecoderRepositoryTests
{
  private sealed class StringDecoder : NullDecoder<string>;

  [Fact]
  public void DecoderFor_RegisteredFactories_ResolvesLazilyAndCachesInstances()
  {
    IDecoder<int> decoder = Substitute.For<IDecoder<int>>();
    StringDecoder typedDecoder = new();
    int calls = 0;
    using ServiceProvider services = new ServiceCollection()
      .AddLogging()
      .AddDecoders(builder => builder
        .AddDecoder<int>(_ => {
          calls++;
          return decoder;
        })
        .AddDecoder<StringDecoder, string>(_ => typedDecoder))
      .BuildServiceProvider();

    IDecoderRepository repository = services.GetRequiredService<IDecoderRepository>();
    Decoder<int>.D factory = repository.DecoderFor<int>();
    calls.ShouldBe(0);
    factory().ShouldBeSameAs(decoder);
    repository.DecoderFor<int>()().ShouldBeSameAs(decoder);
    calls.ShouldBe(1);
    repository.DecoderFor<StringDecoder, string>()().ShouldBeSameAs(typedDecoder);
    services.GetRequiredService<IDecoderRepository>().ShouldBeSameAs(repository);
    services.GetRequiredService<IDecoderRepositoryBuilder>().ShouldNotBeNull();
  }

  [Fact]
  public void DecoderFor_UnregisteredType_ThrowsOnInvocation()
  {
    using ServiceProvider services = new ServiceCollection()
      .AddLogging()
      .AddDecoders(_ => { })
      .BuildServiceProvider();

    Decoder<int>.D factory = services.GetRequiredService<IDecoderRepository>().DecoderFor<int>();
    Action invoke = () => factory();

    invoke.ShouldThrow<InvalidOperationException>().Message.ShouldContain("No decoder for");
  }
}
