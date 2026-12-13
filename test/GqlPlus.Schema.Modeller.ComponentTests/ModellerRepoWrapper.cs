using System.Runtime.CompilerServices;

using GqlPlus.Ast;
using GqlPlus.Modelling;
using GqlPlus.Models;
using Microsoft.Extensions.Logging;

namespace GqlPlus;

internal sealed class ModellerRepoWrapper(
  IModellerRepository repo
) : RepositoryWrapperBase<IModellerRepository, ModellerRepoWrapper>(repo)
  , IModellerRepository
{
  protected override IModellerRepository Wrapper => this;

  public ILoggerFactory LoggerFactory => repo.LoggerFactory;

  public DeferList<ITypeModeller>.D TypeModellers([CallerMemberName] string callerName = "")
    => AddRelationship<ITypeModeller>(callerName)
      .TypeModellers(callerName);

  public DeferOne<IModifierModeller>.D ModifierModeller([CallerMemberName] string callerName = "")
    => AddRelationship<IModifierModeller>(callerName)
      .ModifierModeller(callerName);

  public DeferOne<ITypesModeller>.D TypesModeller([CallerMemberName] string callerName = "")
    => AddRelationship<ITypesModeller>(callerName)
      .TypesModeller(callerName);

  public static void WriteTree(ComponentFixture fixture)
  {
    ModellerRepoWrapper wrapper = new(fixture.GetService<IModellerRepository>());
    wrapper.WriteFactories("Modeller", fixture.GetService<IModellerRepositoryBuilder>());
  }

  public Modeller<TAst, TModel>.D ModellerFor<TAst, TModel>([CallerMemberName] string callerName = "")
    where TAst : IAstError
    where TModel : IModelBase
    => AddRelationship<TModel>(callerName)
      .ModellerFor<TAst, TModel>(callerName);
}
