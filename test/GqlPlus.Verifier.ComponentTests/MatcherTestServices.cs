using GqlPlus.Matching;
using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus;

public sealed class MatcherTestServices : IConfiguresServices
{
  public static IServiceCollection Configure(IServiceCollection services)
    => services
      .AddComponentParsers(false)
      .AddMatchers(b => b
        .AddSchemaMatchers());
}
