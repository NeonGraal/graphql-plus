using System.Runtime.CompilerServices;
using GqlPlus.Factories;
using Microsoft.Extensions.Logging;

namespace GqlPlus.Matching;

internal sealed class MatcherRepoWrapper(
  IMatcherRepository repo
) : RepositoryWrapperBase<IMatcherRepository, MatcherRepoWrapper>(repo)
  , IMatcherRepository
{
  protected override IMatcherRepository Wrapper => this;

  public ILoggerFactory LoggerFactory => repo.LoggerFactory;

  public DeferList<ITypeMatcher>.D TypeMatchers([CallerMemberName] string callerName = "")
    => AddRelationship<ITypeMatcher>(callerName)
      .TypeMatchers(callerName);

  public static void WriteTree(ComponentFixture fixture)
  {
    BaseRepositoryBuilder<IMatcherRepository> repoBuilder =
      (BaseRepositoryBuilder<IMatcherRepository>)fixture.GetService<IMatcherRepositoryBuilder>();

    MatcherRepoWrapper wrapper = new(fixture.GetService<IMatcherRepository>());
    wrapper.WriteFactories("Matcher", repoBuilder.AllFactories, repoBuilder.KeyedLists);
  }

  public Matcher<T>.D MatcherFor<T>([CallerMemberName] string callerName = "")
    => AddRelationship<T>(callerName)
      .MatcherFor<T>(callerName);
}
