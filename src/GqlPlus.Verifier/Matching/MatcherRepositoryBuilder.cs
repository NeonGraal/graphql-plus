using GqlPlus.Ast.Schema;

namespace GqlPlus.Matching;

internal class MatcherRepositoryBuilder
  : BaseRepositoryBuilder<IMatcherRepository>
  , IMatcherRepositoryBuilder
{
  internal readonly FactoryDict Matchers = [];
  internal readonly FactoryList TypeMatchers = [];

  public override IEnumerable<KeyValuePair<Type, Factory<object, IMatcherRepository>>> AllFactories
    => Matchers;

  public override KeyValuePair<Type, FactoryList>[] KeyedLists
    => [FactoriesKeyValue(TypeMatchers.Select(FactoryFor<ITypeMatcher>))];

  public IMatcherRepositoryBuilder AddMatcher<T>(Factory<IMatcher<T>, IMatcherRepository> factory)
    => this.FluentAction(b => b.Matchers[typeof(T)] = factory);

  public IMatcherRepositoryBuilder AddTypeMatcher<T, TMatcher>(Factory<TMatcher, IMatcherRepository> factory)
    where T : IAstType
    where TMatcher : class, IMatcher<T>, ITypeMatcher
    => this.FluentAction(b => {
      b.Matchers[typeof(T)] = factory;
      b.TypeMatchers.Add(factory);
    });

  public IMatcherRepositoryBuilder AddConstraintMatcher(Factory<ITypeMatcher, IMatcherRepository> factory)
    => this.FluentAction(b => b.TypeMatchers.Add(factory));
}
