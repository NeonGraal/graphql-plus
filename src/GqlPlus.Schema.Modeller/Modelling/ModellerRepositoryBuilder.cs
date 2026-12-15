namespace GqlPlus.Modelling;

internal class ModellerRepositoryBuilder
  : BaseRepositoryBuilder<IModellerRepository>
  , IModellerRepositoryBuilder
{
  // Keyed by typeof(IModeller<TAst, TModel>)
  internal readonly FactoryDict Modellers = [];
  internal readonly FactoryList TypeModellerFactories = [];
  internal Factory<IModifierModeller, IModellerRepository>? _modifierFactory;
  internal Factory<ITypesModeller, IModellerRepository>? _typesFactory;

  public override IEnumerable<KeyValuePair<Type, Factory<object, IModellerRepository>>> AllFactories
    => [.. Modellers,
      FactoryKeyValue<IModifierModeller>(_modifierFactory!),
      FactoryKeyValue<ITypesModeller>(_typesFactory!),
      .. TypeModellerFactories.Select(FactoryKeyValue<ITypeModeller>)];
  public override KeyValuePair<Type, FactoryList>[] KeyedLists => [];

  public IModellerRepositoryBuilder AddModeller<TAst, TModel>(Factory<IModeller<TAst, TModel>, IModellerRepository> factory)
    where TAst : IAstError
    where TModel : IModelBase
    => this.FluentAction(b => b.Modellers[typeof(IModeller<TAst, TModel>)] = factory);

  public IModellerRepositoryBuilder AddTypeModeller<TAst, TModel>(Factory<ITypeModeller<TAst, TModel>, IModellerRepository> factory)
    where TAst : IAstError
    where TModel : IModelBase
    => this.FluentAction(b => {
      b.Modellers[typeof(IModeller<TAst, TModel>)] = factory;
      b.TypeModellerFactories.Add(TypeModellerFor<TAst, TModel>);
    });

  public IModellerRepositoryBuilder AddModifierModeller(Factory<IModifierModeller, IModellerRepository> factory)
    => this.FluentAction(b => b._modifierFactory = factory);

  public IModellerRepositoryBuilder AddTypesModeller(Factory<ITypesModeller, IModellerRepository> factory)
    => this.FluentAction(b => b._typesFactory = factory);

  private ITypeModeller TypeModellerFor<TAst, TModel>(IModellerRepository repo)
    where TAst : IAstError
    where TModel : IModelBase
    => (ITypeModeller)/*(object)*/repo.ModellerFor<TAst, TModel>()();
}
