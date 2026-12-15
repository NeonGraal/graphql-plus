using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus;

public sealed class MergerTestServices : IConfiguresServices
{
  public static IServiceCollection Configure(IServiceCollection services)
    => services
      .AddComponentParsers();
}
