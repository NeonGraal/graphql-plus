using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus.Structures;

public static class CodecRepositoryServices
{
  public static IServiceCollection AddDecoders(this IServiceCollection services, Action<IDecoderRepositoryBuilder> config)
    => services
      .AddSingletonFor<IDecoderRepositoryBuilder, DecoderRepositoryBuilder>(new DecoderRepositoryBuilder().FluentInterface(config))
      .AddSingleton<IDecoderRepository, DecoderRepository>();

  public static IServiceCollection AddEncoders(this IServiceCollection services, Action<IEncoderRepositoryBuilder> config)
    => services
      .AddSingletonFor<IEncoderRepositoryBuilder, EncoderRepositoryBuilder>(new EncoderRepositoryBuilder().FluentInterface(config))
      .AddSingleton<IEncoderRepository, EncoderRepository>();
}
