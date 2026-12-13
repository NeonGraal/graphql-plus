namespace GqlPlus.Resolving;

internal class ResolverRepositoryBuilder
  : BaseRepositoryBuilder<IResolverRepository>
  , IResolverRepositoryBuilder
{
  internal readonly FactoryDict Resolvers = [];
  internal readonly FactoryList TypeResolverFactories = [];

  public override IEnumerable<KeyValuePair<Type, Factory<object, IResolverRepository>>> AllFactories
    => [..Resolvers,
    .. TypeResolverFactories.Select(FactoryKeyValue<ITypeResolver>)];
  public override KeyValuePair<Type, FactoryList>[] KeyedLists => [];

  public IResolverRepositoryBuilder AddResolver<TModel>(Factory<IResolver<TModel>, IResolverRepository> factory)
    where TModel : IModelBase
    => this.FluentAction(b => b.Resolvers[typeof(TModel)] = factory);

  public IResolverRepositoryBuilder AddTypeResolver<TModel>(Factory<ITypeResolver, IResolverRepository> factory)
    where TModel : IModelBase
    => this.FluentAction(b => {
      b.Resolvers[typeof(TModel)] = factory;
      b.TypeResolverFactories.Add(r => ((Resolver<TModel>)r.ResolverFor<TModel>()).I);
    });
}
