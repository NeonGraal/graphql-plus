using GqlPlus.Decoding;
using GqlPlus.Factories;
using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus;

public class DecoderRepositoryTests
  : RepositoryTestBase<IDecoderRepository>
{
  [Fact]
  public void DecodeNameFilter()
  {
    // Arrange
    Decoder<string> factory = Services()
      .GetService<IDecoderRepository>()
      .ShouldNotBeNull()
      .DecoderFor<INameFilterDecoder, string>();

    IValue input = new ScalarValue("Test");

    // Act
    IMessages result = factory.Decode(input, out string? output);

    // Assert
    result.ShouldNotBeNull();
    output.ShouldNotBeNull();
  }

  [Fact]
  public void DecodeTypeFilter()
  {
    // Arrange
    Decoder<TypeFilterModel> factory = Services()
      .GetService<IDecoderRepository>()
      .ShouldNotBeNull()
      .DecoderFor<TypeFilterModel>();

    IValue input = new ScalarValue("Test");

    // Act
    IMessages result = factory.Decode(input, out TypeFilterModel? output);

    // Assert
    result.ShouldNotBeNull();
    output.ShouldNotBeNull();
  }

  protected override BaseRepositoryBuilder<IDecoderRepository>? Builder(IServiceProvider services)
    => services.GetService<IDecoderRepositoryBuilder>() as BaseRepositoryBuilder<IDecoderRepository>;
  protected override void Configure(IServiceCollection services)
    => services.AddDecoders(b => b.AddSchemaDecoders());
}
