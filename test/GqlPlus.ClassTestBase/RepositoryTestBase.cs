using GqlPlus.Factories;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace GqlPlus;

public abstract class RepositoryTestBase
  : SubstituteBase
{
  protected IServiceProvider Services()
  {
    IServiceCollection services = new ServiceCollection();
    Configure(services.AddLogging());
    return services.BuildServiceProvider();
  }

  protected abstract void Configure(IServiceCollection services);
}

public abstract class RepositoryTestBase<TRepo>
  : RepositoryTestBase
  where TRepo : class, IRepository
{
  [Fact]
  public void CheckRepository()
    => Services().GetService<TRepo>()
        .ShouldNotBeNull();
}
