using GqlPlus.Factories;
using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus.Decoding;

public class AllDecodersTests
{
  [Fact]
  public void AllDecoders_Repository_IsRegistered()
    => _services.GetService<IDecoderRepository>()
      .ShouldNotBeNull();

  [Fact]
  public void AllDecoders_DecoderForCategoryFilterModel_IsRegistered()
  {
    Decoder<CategoryFilterModel> decoder = _services.GetRequiredService<IDecoderRepository>()
      .DecoderFor<CategoryFilterModel>();

    decoder.I.ShouldNotBeNull();
  }

  [Fact]
  public void AllDecoders_DecoderFactories_ReturnNotNull()
  {
    IDecoderRepository repo = _services.GetRequiredService<IDecoderRepository>();
    BaseRepositoryBuilder<IDecoderRepository> builder = _services.GetRequiredService<IDecoderRepositoryBuilder>()
      .ShouldBeAssignableTo<BaseRepositoryBuilder<IDecoderRepository>>();

    repo.ShouldSatisfyAllConditions([.. builder.AllFactories.Select(entry => CheckDecoder(entry.Value))]);
  }

  private static Action<IDecoderRepository> CheckDecoder(Factory<object, IDecoderRepository> factory)
    => r => factory(r)
        .ShouldNotBeNull($"Decoder for {factory.GetType().ExpandTypeName()} should not be null");

  private readonly IServiceProvider _services = new ServiceCollection()
    .AddLogging()
    .AddDecoders(b => b.AddSchemaDecoders())
    .BuildServiceProvider();
}
