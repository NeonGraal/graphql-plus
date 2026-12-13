using System.Runtime.CompilerServices;
using GqlPlus.Ast;
using GqlPlus.Ast.Operation;
using GqlPlus.Ast.Schema;
using GqlPlus.Factories;
using GqlPlus.Matching;
using GqlPlus.Merging;
using GqlPlus.Verifying.Operation;
using GqlPlus.Verifying.Schema;
using GqlPlus.Verifying.Schema.Simple;
using Microsoft.Extensions.Logging;

namespace GqlPlus.Verifying;

internal sealed class VerifierRepoWrapper(
  IVerifierRepository repo
) : RepositoryWrapperBase<IVerifierRepository, VerifierRepoWrapper>(repo)
  , IVerifierRepository
{
  protected override IVerifierRepository Wrapper => this;

  public ILoggerFactory LoggerFactory => repo.LoggerFactory;

  public static void WriteTree(string label, ComponentFixture fixture)
  {
    BaseRepositoryBuilder<IVerifierRepository> repoBuilder =
      (BaseRepositoryBuilder<IVerifierRepository>)fixture.GetService<IVerifierRepositoryBuilder>();

    VerifierRepoWrapper wrapper = new(fixture.GetService<IVerifierRepository>());
    wrapper.WriteFactories(label + "Verifier", repoBuilder.AllFactories);
  }

  public AliasVerifier<T>.D AliasedFor<T>([CallerMemberName] string callerName = "")
    where T : IAstAliased
    => AddRelationship<T>(callerName)
      .AliasedFor<T>(callerName);
  public DeferList<IVerifyDomain>.D GetDomains([CallerMemberName] string callerName = "")
    => AddRelationship<IVerifyDomain>(callerName)
      .GetDomains(callerName);
  public IdentifiedVerifier<TUsage, TIdentified>.D IdentifiedFor<TUsage, TIdentified>([CallerMemberName] string callerName = "")
    where TUsage : IAstError
    where TIdentified : IAstIdentified
  {
    AddRelationship<TUsage>(callerName);
    return AddRelationship<TIdentified>(callerName)
        .IdentifiedFor<TUsage, TIdentified>(callerName);
  }

  public Matcher<T>.D MatcherFor<T>([CallerMemberName] string callerName = "")
    => AddRelationship<T>(callerName)
      .MatcherFor<T>(callerName);
  public MergerOne<T>.D MergerFor<T>([CallerMemberName] string callerName = "")
    where T : IAstError
    => AddRelationship<T>(callerName)
      .MergerFor<T>(callerName);
  public UsageVerifier<T>.D UsageFor<T>([CallerMemberName] string callerName = "")
    where T : IAstAliased
    => AddRelationship<T>(callerName)
      .UsageFor<T>(callerName);
  public Verifier<T>.D VerifierFor<T>([CallerMemberName] string callerName = "")
    => AddRelationship<T>(callerName)
      .VerifierFor<T>(callerName);
}
