namespace GqlPlus.Resolving;

public interface IResolverRepositoryBuilder
  : IRepositoryBuilder<IResolverRepository>
{
  IResolverRepositoryBuilder AddResolver<TModel>(Factory<IResolver<TModel>, IResolverRepository> factory)
    where TModel : IModelBase;

  IResolverRepositoryBuilder AddTypeResolver<TModel>(Factory<ITypeResolver, IResolverRepository> factory)
    where TModel : IModelBase;
}
