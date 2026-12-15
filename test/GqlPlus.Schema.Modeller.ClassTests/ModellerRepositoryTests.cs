using GqlPlus.Factories;
using GqlPlus.Modelling;
using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus;

public class ModellerRepositoryTests
  : RepositoryTestBase<IModellerRepository>
{
  [Fact]
  public void ModelSchema()
  {
    // Arrange
    Modeller<IAstSchema, SchemaModel> factory = Services()
      .GetService<IModellerRepository>()
      .ShouldNotBeNull()
      .ModellerFor<IAstSchema, SchemaModel>();

    IAstSchema schema = A.Of<IAstSchema>();
    Map<TypeKindModel> typeKinds = [];

    // Act
    SchemaModel result = factory.ToModel(schema, typeKinds);

    //Assert
    result.ShouldNotBeNull();
  }

  protected override BaseRepositoryBuilder<IModellerRepository>? Builder(IServiceProvider services)
    => services.GetService<ModellerRepositoryBuilder>();
  protected override void Configure(IServiceCollection services)
    => services.AddModellers(b => b.AddSchemaModellers());
}
