using GqlPlus.Factories;
using GqlPlus.Resolving;
using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus;

public class ResolverRepositoryTests
  : RepositoryTestBase<IResolverRepository>
{
  [Fact]
  public void ResolveSchema()
  {
    // Arrange
    Resolver<SchemaModel> factory = Services()
      .GetService<IResolverRepository>()
      .ShouldNotBeNull()
      .ResolverFor<SchemaModel>();

    IResolveContext context = A.Of<IResolveContext>();
    SchemaModel schema = new("Test", "");

    // Act
    SchemaModel result = factory.Resolve(schema, context).ShouldNotBeNull();

    // Assert
    result.ShouldNotBeNull();
  }

  protected override BaseRepositoryBuilder<IResolverRepository>? Builder(IServiceProvider services)
    => services.GetService<ResolverRepositoryBuilder>();
  protected override void Configure(IServiceCollection services)
    => services.AddResolvers(b => b.AddSchemaResolvers());
}
