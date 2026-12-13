using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus;

public static class DiHelpers
{
  public static IServiceCollection AddSingletonFor<TService, TImplementation>(
      this IServiceCollection services,
      [NotNull] TImplementation instance)
    where TService : class
    where TImplementation : class, TService
    => services
      .AddSingleton<TService>(instance)
      .AddSingleton(instance);
}
