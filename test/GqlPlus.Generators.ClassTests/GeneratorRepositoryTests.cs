using System.Security.AccessControl;
using GqlPlus.Generating;
using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus;

public class GeneratorRepositoryTests
  : RepositoryTestBase
{
  [Fact]
  public void GeneratorRepository()
    => Services().GetService<IGeneratorRepository>()
        .ShouldNotBeNull();

  [Fact]
  public void CheckFactories()
    => AllFactoriesShouldBeInvokable(_ => new GeneratorRepositoryBuilder());

  [Fact]
  public void GenerateSchema()
  {
    // Arrange
    Generator<IAstSchema> factory = Services()
      .GetService<IGeneratorRepository>()
      .ShouldNotBeNull()
      .GeneratorFor<IAstSchema>();

    IAstSchema ast = A.Of<IAstSchema>();
    GqlpGeneratorOptions generatorOptions = new("Test", GqlpBaseType.Interface, GqlpGeneratorType.Interface);
    GqlpModelOptions modelOptions = new("Test.Test", "Test");
    GqlpGeneratorContext context = new(".", modelOptions) {
      GeneratorName = "TestGenerator",
      GeneratorVersion = "1.0.0",
      GeneratorOptions = generatorOptions,
    };
    // Act
    factory.Generate(ast, context);
  }

  protected override void Configure(IServiceCollection services)
    => services.AddGenerators();
}
