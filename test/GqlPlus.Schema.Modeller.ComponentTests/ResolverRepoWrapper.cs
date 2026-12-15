using System.Runtime.CompilerServices;
using GqlPlus.Models;
using GqlPlus.Resolving;
using Microsoft.Extensions.Logging;

namespace GqlPlus;

internal sealed class ResolverRepoWrapper(
  IResolverRepository repo
) : RepositoryWrapperBase<IResolverRepository, ResolverRepoWrapper>(repo)
  , IResolverRepository
{
  protected override IResolverRepository Wrapper => this;

  public ILoggerFactory LoggerFactory => repo.LoggerFactory;

  public DeferList<ITypeResolver>.D TypeResolvers([CallerMemberName] string callerName = "")
    => AddRelationship<ITypeResolver>(callerName)
      .TypeResolvers(callerName);

  public static void WriteTree(ComponentFixture fixture)
  {
    ResolverRepoWrapper wrapper = new(fixture.GetService<IResolverRepository>());
    wrapper.WriteFactories("Resolver", fixture.GetService<IResolverRepositoryBuilder>());
  }

  public Resolver<T>.D ResolverFor<T>([CallerMemberName] string callerName = "")
    where T : IModelBase
    => AddRelationship<T>(callerName)
      .ResolverFor<T>(callerName);
}
