using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus.Structures;

public class EncoderRepositoryTests
{
  private interface IListEncoder;
  private sealed class StringEncoder : IListEncoder, IEncoder<string>
  {
    public IGqlpValue Encode(string input) => throw new NotSupportedException();
  }
  private sealed class IntEncoder : IListEncoder, IEncoder<int>
  {
    public IGqlpValue Encode(int input) => throw new NotSupportedException();
  }

  [Fact]
  public void EncoderFor_RegisteredFactory_ResolvesLazilyAndCachesInstance()
  {
    IEncoder<string> encoder = Substitute.For<IEncoder<string>>();
    int calls = 0;
    using ServiceProvider services = new ServiceCollection()
      .AddLogging()
      .AddEncoders(builder => builder.AddEncoder<string>(_ => {
        calls++;
        return encoder;
      }))
      .BuildServiceProvider();

    IEncoderRepository repository = services.GetRequiredService<IEncoderRepository>();
    Encoder<string>.D factory = repository.EncoderFor<string>();
    calls.ShouldBe(0);
    factory().ShouldBeSameAs(encoder);
    repository.EncoderFor<string>()().ShouldBeSameAs(encoder);
    calls.ShouldBe(1);
  }

  [Fact]
  public void EncodersFor_RegisteredList_PreservesOrderAndSharesCachedEncoders()
  {
    StringEncoder first = new();
    IntEncoder second = new();
    int calls = 0;
    using ServiceProvider services = new ServiceCollection()
      .AddLogging()
      .AddEncoders(builder => builder
        .AddListEncoder<IListEncoder, StringEncoder, string>(_ => {
          calls++;
          return first;
        })
        .AddListEncoder<IListEncoder, IntEncoder, int>(_ => second))
      .BuildServiceProvider();

    IEncoderRepository repository = services.GetRequiredService<IEncoderRepository>();
    DeferList<IListEncoder>.D factory = repository.EncodersFor<IListEncoder>();
    calls.ShouldBe(0);
    IEnumerable<IListEncoder> list = factory();
    list.ToArray().ShouldBe([first, second]);
    repository.EncoderFor<string>()().ShouldBeSameAs(first);
    repository.EncoderFor<int>()().ShouldBeSameAs(second);
    factory().ShouldBeSameAs(list);
    calls.ShouldBe(1);
    services.GetRequiredService<IEncoderRepository>().ShouldBeSameAs(repository);
    services.GetRequiredService<IEncoderRepositoryBuilder>().ShouldNotBeNull();
  }

  [Fact]
  public void EncoderFor_UnregisteredType_ThrowsOnInvocation()
  {
    using ServiceProvider services = new ServiceCollection()
      .AddLogging()
      .AddEncoders(_ => { })
      .BuildServiceProvider();

    IEncoderRepository repository = services.GetRequiredService<IEncoderRepository>();
    Action encoder = () => repository.EncoderFor<int>()();
    Action list = () => repository.EncodersFor<IListEncoder>()();

    encoder.ShouldThrow<InvalidOperationException>().Message.ShouldContain("No encoder for");
    list.ShouldThrow<InvalidOperationException>().Message.ShouldContain("No factories of");
  }
}
