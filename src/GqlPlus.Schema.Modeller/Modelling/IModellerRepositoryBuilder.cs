namespace GqlPlus.Modelling;

public interface IModellerRepositoryBuilder
  : IRepositoryBuilder<IModellerRepository>
{
  IModellerRepositoryBuilder AddModeller<TAst, TModel>(Factory<IModeller<TAst, TModel>, IModellerRepository> factory)
    where TAst : IAstError
    where TModel : IModelBase;

  IModellerRepositoryBuilder AddTypeModeller<TAst, TModel>(Factory<ITypeModeller<TAst, TModel>, IModellerRepository> factory)
    where TAst : IAstError
    where TModel : IModelBase;

  IModellerRepositoryBuilder AddModifierModeller(Factory<IModifierModeller, IModellerRepository> factory);
  IModellerRepositoryBuilder AddTypesModeller(Factory<ITypesModeller, IModellerRepository> factory);
}
