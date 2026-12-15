using GqlPlus.Encoding;
using GqlPlus.Factories;
using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus;

public class EncoderRepositoryTests
  : RepositoryTestBase<IEncoderRepository>
{
  [Fact]
  public void EncodeSchema()
  {
    Encoder<SchemaModel> factory = Services()
      .GetService<IEncoderRepository>()
      .ShouldNotBeNull()
      .EncoderFor<SchemaModel>();

    SchemaModel input = new("Test", "");

    // Act
    IGqlpValue result = factory.Encode(input);

    // Assert
    result.ShouldNotBeNull();
  }

  protected override BaseRepositoryBuilder<IEncoderRepository>? Builder(IServiceProvider services)
    => services.GetService<IEncoderRepositoryBuilder>() as BaseRepositoryBuilder<IEncoderRepository>;
  protected override void Configure(IServiceCollection services)
    => services.AddEncoders(b => b.AddSchemaEncoders());
}
