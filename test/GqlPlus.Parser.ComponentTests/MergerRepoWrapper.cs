using System.Runtime.CompilerServices;

using GqlPlus.Ast.Schema;
using GqlPlus.Merging;
using Microsoft.Extensions.Logging;

namespace GqlPlus;

internal sealed class MergerRepoWrapper(
  IMergerRepository repo
) : RepositoryWrapperBase<IMergerRepository, MergerRepoWrapper>(repo)
  , IMergerRepository
{
  protected override IMergerRepository Wrapper => this;

  public ILoggerFactory LoggerFactory => repo.LoggerFactory;

  public static void WriteTree(ComponentFixture fixture)
  {
    MergerRepoWrapper wrapper = new(fixture.GetService<IMergerRepository>());
    wrapper.WriteFactories("Merger", fixture.GetService<IMergerRepositoryBuilder>());
  }

  public MergerList<T>.D AllMergersFor<T>([CallerMemberName] string callerName = "")
    where T : IAstType
    => AddRelationship<T>(callerName)
      .AllMergersFor<T>(callerName);
  public MergerOne<T>.D MergerFor<T>([CallerMemberName] string callerName = "")
    where T : IAstError
    => AddRelationship<T>(callerName)
      .MergerFor<T>(callerName);
}
