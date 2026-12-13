using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus;

// Marker implemented by each namespace-scoped `Startup` class so it can be
// used as the type argument of ComponentFixture<TStartup>.
public interface IConfiguresServices
{
  static abstract IServiceCollection Configure(IServiceCollection services);
}

// Test fixture (used via Xunit's IClassFixture<>) that builds the services
// for a namespace-scoped Startup, replacing Xunit.DependencyInjection's
// constructor injection with a plain IServiceProvider built once per test class.
public sealed class ComponentFixture<TStartup>
  : ComponentFixture, IDisposable
  where TStartup : IConfiguresServices
{
  public override IServiceCollection ServiceCollection { get; } = TStartup.Configure(new ServiceCollection());

  public ComponentFixture()
    => Services = ServiceCollection.BuildServiceProvider();

  public void Dispose()
    => (Services as IDisposable)?.Dispose();
}

public abstract class ComponentFixture()
{
  public abstract IServiceCollection ServiceCollection { get; }
  public IServiceProvider? Services { get; protected set; }

  public TService GetService<TService>()
    where TService : notnull
    => Services.ThrowIfNull().GetRequiredService<TService>();
}
