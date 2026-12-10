using GqlPlus.Generating;
using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus;

public class GeneratorRepositoryTests : SubstituteBase
{
  [Fact]
  public void GeneratorRepository()
  {
    IServiceProvider services = new ServiceCollection()
      .AddLogging()
      .AddGenerators()
      .BuildServiceProvider();

    services.GetService<IGeneratorRepository>()
        .ShouldNotBeNull();
  }

  [Fact]
  public void GenerateSchema()
  {
    // Arrange
    IServiceProvider services = new ServiceCollection()
      .AddLogging()
      .AddGenerators()
      .BuildServiceProvider();

    Generator<IAstSchema> factory = services
      .GetService<IGeneratorRepository>()
      .ShouldNotBeNull()
      .GeneratorFor<IAstSchema>();

    IAstSchema ast = A.Of<IAstSchema>();
    GqlpGeneratorOptions generatorOptions = new("Test", GqlpBaseType.Interface, GqlpGeneratorType.Interface);
    GqlpModelOptions modelOptions = new("Test.Test", "Test");
    GqlpGeneratorContext context = new(".", generatorOptions, modelOptions);

    // Act
    factory.Generate(ast, context);
  }
}
