using System.Diagnostics.CodeAnalysis;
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

  [SuppressMessage("Design", "CA1031:Do not catch general exception types")]
  protected void AllFactoriesShouldBeInvokable<TRepo>(
    Func<IServiceProvider, BaseRepositoryBuilder<TRepo>?> factory
  ) where TRepo : class, IRepository
  {
    IServiceProvider services = Services();

    BaseRepositoryBuilder<TRepo> builder = factory
      .ThrowIfNull()
      .Invoke(services)
      .ShouldNotBeNull();
    TRepo repository = services
      .GetService<TRepo>()
      .ShouldNotBeNull();
    string[] TryFactory(KeyValuePair<Type, Factory<object, TRepo>> factory)
    {
      string typeName = factory.Key.FullTypeName();
      try {
        return factory.Value.Invoke(repository) is null
          ? ["Factory for " + typeName + " returned null"]
          : [];
      } catch (Exception ex) {
        return ["Exception invoking factory for type " + typeName + ": " + ex.Message];
      }
    }

    List<string> errors = [
      .. builder.KeyedLists
        .SelectMany(kl => kl.Value.Select(f => f.ToKeyValue(kl.Key)))
        .Concat(builder.AllFactories)
        .SelectMany(TryFactory)];

    errors.ShouldBeEmpty();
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

  [Fact]
  public void CheckFactories()
    => AllFactoriesShouldBeInvokable<TRepo>(Builder);

  protected abstract BaseRepositoryBuilder<TRepo>? Builder(IServiceProvider services);
}
