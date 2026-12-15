using GqlPlus.Factories;
using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus.Encoding;

public class AllEncodersTests
{
  [Fact]
  public void AllEncoders_Repository_IsRegistered()
    => _services.GetService<IEncoderRepository>()
      .ShouldNotBeNull();

  [Fact]
  public void AllEncoders_EncoderForSimple_IsRegistered()
  {
    Encoder<SimpleModel> encoder = _services.GetRequiredService<IEncoderRepository>()
      .EncoderFor<SimpleModel>();

    encoder.I.ShouldNotBeNull();
  }

  [Fact]
  public void AllEncoders_TypeEncoders_ReturnNotEmpty()
  {
    DeferList<ITypeEncoder> encoders = _services.GetRequiredService<IEncoderRepository>()
      .EncodersFor<ITypeEncoder>();

    encoders.ShouldNotBeEmpty();
  }

  [Fact]
  public void AllEncoders_EncoderFactories_ReturnNotNull()
  {
    IEncoderRepository repo = _services.GetRequiredService<IEncoderRepository>();
    BaseRepositoryBuilder<IEncoderRepository> builder = _services.GetRequiredService<IEncoderRepositoryBuilder>()
      .ShouldBeAssignableTo<BaseRepositoryBuilder<IEncoderRepository>>();

    repo.ShouldSatisfyAllConditions([.. builder.AllFactories.Select(entry => CheckEncoder(entry.Value))]);
  }

  [Fact]
  public void AllEncoders_EncodersForFactories_ReturnNotNull()
  {
    IEncoderRepository repo = _services.GetRequiredService<IEncoderRepository>();
    DeferList<ITypeEncoder> encoders = repo.EncodersFor<ITypeEncoder>();

    repo.ShouldSatisfyAllConditions([.. encoders.Select(CheckTypeEncoder)]);
  }

  private static Action<IEncoderRepository> CheckEncoder(Factory<object, IEncoderRepository> factory)
    => r => factory(r)
        .ShouldNotBeNull($"Encoder for {factory.GetType().ExpandTypeName()} should not be null");

  private static Action<IEncoderRepository> CheckTypeEncoder(ITypeEncoder encoder)
    => r => encoder
        .ShouldNotBeNull($"Type encoder for {encoder.GetType().ExpandTypeName()} should not be null");

  private readonly IServiceProvider _services = new ServiceCollection()
    .AddLogging()
    .AddEncoders(b => b.AddSchemaEncoders())
    .BuildServiceProvider();
}
